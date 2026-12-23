using System.Security.Claims;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Cart;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Controllers;

public class CartController : Controller
{
    public const string VoucherSessionKey = "BepThanBBQ.AppliedVoucherCode";

    private readonly ApplicationDbContext _context;
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly IPromotionService _promotionService;

    public CartController(
        ApplicationDbContext context,
        ICartService cartService,
        IOrderService orderService,
        IPromotionService promotionService)
    {
        _context = context;
        _cartService = cartService;
        _orderService = orderService;
        _promotionService = promotionService;
    }

    [HttpGet("/gio-hang")]
    public async Task<IActionResult> Index()
    {
        var (userId, sessionId) = ResolveOwner(createIfMissing: false);
        var items = (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(sessionId))
            ? await _cartService.GetItemsAsync(userId, sessionId)
            : new();

        var subTotal = items.Sum(i => i.Dish.Price * i.Quantity);
        var voucherCode = HttpContext.Session.GetString(VoucherSessionKey);
        var pricing = await _orderService.CalculatePricingAsync(subTotal, OrderType.Delivery, voucherCode);

        if (!string.IsNullOrEmpty(voucherCode) && !pricing.VoucherValid && subTotal > 0)
        {
            HttpContext.Session.Remove(VoucherSessionKey);
        }

        var now = VnTime.Now;
        var promotions = await _context.Promotions
            .AsNoTracking()
            .Where(p => p.IsActive && p.IsPublic && p.StartDate <= now && p.EndDate >= now)
            .OrderBy(p => p.MinOrderAmount)
            .Take(3)
            .ToListAsync();

        var model = new CartIndexViewModel
        {
            Items = items,
            SubTotal = pricing.SubTotal,
            ShippingFee = pricing.ShippingFee,
            FreeShippingThreshold = pricing.FreeShippingThreshold,
            RemainingForFreeShip = pricing.RemainingForFreeShip,
            AppliedVoucherCode = pricing.VoucherValid ? pricing.AppliedVoucherCode : null,
            DiscountAmount = pricing.DiscountAmount,
            TotalAmount = pricing.TotalAmount,
            AvailablePromotions = promotions
        };

        return View(model);
    }

    [HttpPost("/Cart/AddAjax")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddAjax(int dishId, int quantity = 1, string? note = null)
    {
        var (userId, sessionId) = ResolveOwner(createIfMissing: true);

        try
        {
            await _cartService.AddOrIncrementAsync(userId, sessionId, dishId, quantity, note);
            var totalCount = await _cartService.GetTotalQuantityAsync(userId, sessionId);
            return Json(new
            {
                success = true,
                message = "Đã thêm món vào giỏ hàng!",
                totalCount
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    [HttpPost("/Cart/UpdateQuantityAjax")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateQuantityAjax(int cartItemId, int quantity)
    {
        var (userId, sessionId) = ResolveOwner(createIfMissing: true);
        await _cartService.UpdateQuantityAsync(userId, sessionId, cartItemId, quantity);
        return await BuildCartSummaryJsonAsync(userId, sessionId, cartItemId, "Đã cập nhật số lượng.");
    }

    [HttpPost("/Cart/RemoveAjax")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveAjax(int cartItemId)
    {
        var (userId, sessionId) = ResolveOwner(createIfMissing: true);
        await _cartService.RemoveItemAsync(userId, sessionId, cartItemId);
        return await BuildCartSummaryJsonAsync(userId, sessionId, cartItemId, "Đã xóa món khỏi giỏ hàng.");
    }

    [HttpPost("/Cart/ApplyVoucherAjax")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyVoucherAjax(string? code)
    {
        var (userId, sessionId) = ResolveOwner(createIfMissing: true);
        var items = await _cartService.GetItemsAsync(userId, sessionId);
        var subTotal = items.Sum(i => i.Dish.Price * i.Quantity);

        var check = await _promotionService.ValidateAndCalculateAsync(code, subTotal);
        if (!check.IsValid || check.Promotion is null)
        {
            return Json(new { success = false, message = check.Message });
        }

        HttpContext.Session.SetString(VoucherSessionKey, check.Promotion.Code);
        return await BuildCartSummaryJsonAsync(userId, sessionId, null, check.Message);
    }

    [HttpPost("/Cart/RemoveVoucherAjax")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveVoucherAjax()
    {
        var (userId, sessionId) = ResolveOwner(createIfMissing: true);
        HttpContext.Session.Remove(VoucherSessionKey);
        return await BuildCartSummaryJsonAsync(userId, sessionId, null, "Đã gỡ mã khuyến mãi.");
    }

    [HttpGet("/Cart/Count")]
    public async Task<IActionResult> Count()
    {
        var (userId, sessionId) = ResolveOwner(createIfMissing: false);
        var totalCount = (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(sessionId))
            ? await _cartService.GetTotalQuantityAsync(userId, sessionId)
            : 0;

        return Json(new { totalCount });
    }

    private (string? UserId, string SessionId) ResolveOwner(bool createIfMissing)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var sessionId = createIfMissing
            ? CartSessionHelper.GetOrCreateCartSessionId(HttpContext)
            : (CartSessionHelper.TryGetCartSessionId(HttpContext) ?? string.Empty);

        return (userId, sessionId);
    }

    private async Task<IActionResult> BuildCartSummaryJsonAsync(
        string? userId,
        string sessionId,
        int? affectedItemId,
        string message)
    {
        var items = await _cartService.GetItemsAsync(userId, sessionId);
        var subTotal = items.Sum(i => i.Dish.Price * i.Quantity);
        var totalCount = items.Sum(i => i.Quantity);
        var voucherCode = HttpContext.Session.GetString(VoucherSessionKey);

        var pricing = await _orderService.CalculatePricingAsync(subTotal, OrderType.Delivery, voucherCode);
        if (!string.IsNullOrEmpty(voucherCode) && !pricing.VoucherValid)
        {
            HttpContext.Session.Remove(VoucherSessionKey);
        }

        var affectedItem = affectedItemId.HasValue
            ? items.FirstOrDefault(i => i.Id == affectedItemId.Value)
            : null;

        return Json(new
        {
            success = true,
            message,
            totalCount,
            isEmpty = items.Count == 0,
            itemRemoved = affectedItemId.HasValue && affectedItem is null,
            itemQuantity = affectedItem?.Quantity ?? 0,
            itemLineTotal = affectedItem is not null ? affectedItem.Dish.Price * affectedItem.Quantity : 0m,
            subTotal = pricing.SubTotal,
            shippingFee = pricing.ShippingFee,
            freeShippingThreshold = pricing.FreeShippingThreshold,
            remainingForFreeShip = pricing.RemainingForFreeShip,
            discountAmount = pricing.DiscountAmount,
            appliedVoucherCode = pricing.VoucherValid ? pricing.AppliedVoucherCode : null,
            totalAmount = pricing.TotalAmount
        });
    }
}
