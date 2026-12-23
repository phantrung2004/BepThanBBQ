using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Services.Implementations;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ISettingService _settingService;
    private readonly IPromotionService _promotionService;
    private readonly IConfiguration _configuration;

    public OrderService(
        ApplicationDbContext context,
        ISettingService settingService,
        IPromotionService promotionService, IConfiguration configuration)
    {
        _context = context;
        _settingService = settingService;
        _promotionService = promotionService;
        _configuration = configuration;
    }

    public async Task<OrderPricingResult> CalculatePricingAsync(decimal subTotal, OrderType orderType, string? voucherCode)
    {
        var defaultShip = await _settingService.GetDecimalAsync(SettingKeys.DefaultShippingFee, 30000);
        var freeThreshold = await _settingService.GetDecimalAsync(SettingKeys.FreeShippingThreshold, 500000);

        decimal shippingFee = 0;
        if (subTotal > 0 && orderType == OrderType.Delivery && subTotal < freeThreshold)
        {
            shippingFee = defaultShip;
        }

        var remainingForFreeShip = Math.Max(0, freeThreshold - subTotal);

        decimal discountAmount = 0;
        string? appliedCode = null;
        string? voucherMsg = null;
        bool voucherValid = false;

        if (!string.IsNullOrWhiteSpace(voucherCode))
        {
            var promoCheck = await _promotionService.ValidateAndCalculateAsync(voucherCode, subTotal);
            voucherValid = promoCheck.IsValid;
            voucherMsg = promoCheck.Message;
            if (promoCheck.IsValid && promoCheck.Promotion is not null)
            {
                discountAmount = promoCheck.DiscountAmount;
                appliedCode = promoCheck.Promotion.Code;
            }
        }

        var totalAmount = Math.Max(0, subTotal + shippingFee - discountAmount);

        return new OrderPricingResult(
            subTotal,
            shippingFee,
            discountAmount,
            totalAmount,
            freeThreshold,
            remainingForFreeShip,
            appliedCode,
            voucherMsg,
            voucherValid);
    }

    public async Task<Order> CreateOrderAsync(CreateOrderRequest request)
    {
        if (request.OrderType == OrderType.Delivery && string.IsNullOrWhiteSpace(request.DeliveryAddress))
        {
            throw new InvalidOperationException("Vui lòng nhập địa chỉ giao hàng.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

        var cartQuery = !string.IsNullOrEmpty(request.UserId)
            ? _context.CartItems.Where(c => c.UserId == request.UserId)
            : _context.CartItems.Where(c => c.SessionId == request.SessionId && c.UserId == null);

        var cartItems = await cartQuery
            .Include(c => c.Dish)
            .Where(c => c.Dish.IsActive && c.Dish.IsAvailable)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        if (cartItems.Count == 0)
        {
            throw new InvalidOperationException("Giỏ hàng của bạn hiện đang trống hoặc món đã tạm hết.");
        }

        var subTotal = cartItems.Sum(c => c.Dish.Price * c.Quantity);
        var pricing = await CalculatePricingAsync(subTotal, request.OrderType, request.VoucherCode);

        Promotion? trackedPromo = null;
        if (pricing.VoucherValid && !string.IsNullOrWhiteSpace(pricing.AppliedVoucherCode))
        {
            trackedPromo = await _context.Promotions
                .FirstOrDefaultAsync(p => p.Code == pricing.AppliedVoucherCode);

            if (trackedPromo is not null)
            {
                trackedPromo.UsedCount += 1;
            }
        }

        var now = VnTime.Now;
        var orderCode = await GenerateOrderCodeAsync(now);

        var order = new Order
        {
            OrderCode = orderCode,
            UserId = request.UserId,
            PromotionId = trackedPromo?.Id,
            PromotionCode = trackedPromo?.Code,
            CustomerName = request.CustomerName.Trim(),
            PhoneNumber = request.PhoneNumber.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            OrderType = request.OrderType,
            DeliveryAddress = request.OrderType == OrderType.Delivery ? request.DeliveryAddress?.Trim() : null,
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            SubTotal = pricing.SubTotal,
            ShippingFee = pricing.ShippingFee,
            DiscountAmount = pricing.DiscountAmount,
            TotalAmount = pricing.TotalAmount,
            PaymentMethod = request.PaymentMethod,
            PaymentStatus = PaymentStatus.Unpaid,
            Status = OrderStatus.Pending,
            CreatedAt = now,
            OrderItems = cartItems.Select(c => new OrderItem
            {
                DishId = c.DishId,
                DishName = c.Dish.Name,
                DishImageUrl = c.Dish.ImageUrl,
                UnitPrice = c.Dish.Price,
                Quantity = c.Quantity,
                LineTotal = c.Dish.Price * c.Quantity,
                Note = c.Note
            }).ToList()
        };

        if (order.PaymentMethod == PaymentMethod.BankTransfer)
        {
            if (!VietQrHelper.IsConfigured(_configuration) || order.TotalAmount <= 0 || order.TotalAmount != decimal.Truncate(order.TotalAmount))
                throw new InvalidOperationException("Thông tin thanh toán QR không hợp lệ.");
            order.QrBankId = _configuration["VietQR:BankId"];
            order.QrAccountNumber = _configuration["VietQR:AccountNumber"];
            order.QrAccountHolder = _configuration["VietQR:AccountHolder"];
        }
        await _context.Orders.AddAsync(order);
        _context.CartItems.RemoveRange(cartItems);
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return order;
    }

    public async Task<(bool Success, string Message)> CancelCustomerOrderAsync(int orderId, string userId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

        if (order is null)
        {
            return (false, "Không tìm thấy đơn hàng.");
        }

        if (order.Status != OrderStatus.Pending || order.PaymentStatus != PaymentStatus.Unpaid)
        {
            return (false, "Chỉ có thể hủy đơn hàng đang ở trạng thái Chờ xác nhận.");
        }

        if (order.PromotionId.HasValue)
        {
            var promo = await _context.Promotions.FindAsync(order.PromotionId.Value);
            if (promo != null && promo.UsedCount > 0) promo.UsedCount--;
        }
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = VnTime.Now;
        order.AdminNote = string.IsNullOrWhiteSpace(order.AdminNote)
            ? "Khách hàng chủ động hủy đơn."
            : $"{order.AdminNote} | Khách hàng chủ động hủy đơn.";

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return (true, $"Đã hủy đơn hàng {order.OrderCode} thành công.");
    }

    private async Task<string> GenerateOrderCodeAsync(DateTime now)
    {
        var prefix = $"BTB-ORD-{now:yyyyMMdd}-";
        for (var i = 0; i < 10; i++)
        {
            var suffix = Random.Shared.Next(1000, 9999);
            var candidate = $"{prefix}{suffix}";
            if (!await _context.Orders.AnyAsync(o => o.OrderCode == candidate))
            {
                return candidate;
            }
        }

        return $"{prefix}{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
    }
}
