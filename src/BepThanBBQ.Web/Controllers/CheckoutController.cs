using System.Security.Claims;
using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Checkout;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Controllers;

public class CheckoutController : Controller
{
    private const string LastOrderSessionKey = "BepThanBBQ.LastOrderCode";

    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ICartService _cartService;
    private readonly IOrderService _orderService;
    private readonly ISettingService _settingService;
    private readonly UserManager<ApplicationUser> _userManager;

    public CheckoutController(
        ApplicationDbContext context,
        ICartService cartService,
        IOrderService orderService,
        ISettingService settingService,
        UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
        _cartService = cartService;
        _orderService = orderService;
        _settingService = settingService;
        _userManager = userManager;
    }

    [HttpGet("/thanh-toan")]
    public async Task<IActionResult> Index()
    {
        var (userId, sessionId) = ResolveOwner();
        var items = (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(sessionId))
            ? await _cartService.GetItemsAsync(userId, sessionId)
            : new();

        if (items.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng của bạn đang trống. Vui lòng chọn món trước khi thanh toán.";
            return RedirectToAction("Index", "Cart");
        }

        var model = new CheckoutViewModel
        {
            OrderType = OrderType.Delivery,
            PaymentMethod = PaymentMethod.CashOnDelivery,
            VoucherCode = HttpContext.Session.GetString(CartController.VoucherSessionKey)
        };

        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is not null)
            {
                model.CustomerName = user.FullName;
                model.PhoneNumber = user.PhoneNumber ?? string.Empty;
                model.Email = user.Email;
                model.DeliveryAddress = user.Address;
            }
        }

        await PopulateSummaryAsync(model, items);
        return View(model);
    }

    [HttpPost("/thanh-toan")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel model)
    {
        var (userId, sessionId) = ResolveOwner();
        var items = (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(sessionId))
            ? await _cartService.GetItemsAsync(userId, sessionId)
            : new();

        if (items.Count == 0)
        {
            TempData["Error"] = "Giỏ hàng của bạn hiện đang trống.";
            return RedirectToAction("Index", "Cart");
        }

        if (model.OrderType == OrderType.Delivery && string.IsNullOrWhiteSpace(model.DeliveryAddress))
        {
            ModelState.AddModelError(nameof(model.DeliveryAddress), "Vui lòng nhập địa chỉ giao hàng.");
        }

        if (!Enum.IsDefined(model.PaymentMethod) || !Enum.IsDefined(model.OrderType))
            ModelState.AddModelError(string.Empty, "Phương thức đặt hàng không hợp lệ.");
        if (model.PaymentMethod == PaymentMethod.BankTransfer && !VietQrHelper.IsConfigured(_configuration))
            ModelState.AddModelError(nameof(model.PaymentMethod), "Thanh toán QR chưa được cấu hình. Vui lòng chọn phương thức khác.");

        if (!ModelState.IsValid)
        {
            await PopulateSummaryAsync(model, items);
            return View(model);
        }

        try
        {
            var voucherToUse = !string.IsNullOrWhiteSpace(model.VoucherCode)
                ? model.VoucherCode
                : HttpContext.Session.GetString(CartController.VoucherSessionKey);

            var order = await _orderService.CreateOrderAsync(new CreateOrderRequest(
                userId,
                sessionId,
                model.CustomerName,
                model.PhoneNumber,
                model.Email,
                model.OrderType,
                model.DeliveryAddress,
                model.Note,
                model.PaymentMethod,
                voucherToUse));

            HttpContext.Session.Remove(CartController.VoucherSessionKey);
            HttpContext.Session.SetString(LastOrderSessionKey, order.OrderCode);

            TempData["Success"] = $"Đặt hàng thành công! Mã đơn hàng của bạn là {order.OrderCode}.";
            return RedirectToAction(nameof(Success), new { orderCode = order.OrderCode });
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateSummaryAsync(model, items);
            return View(model);
        }
    }

    [HttpGet("/thanh-toan/thanh-cong/{orderCode}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Success(string orderCode)
    {
        if (string.IsNullOrWhiteSpace(orderCode))
        {
            return RedirectToAction("Index", "Home");
        }

        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

        if (order is null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var lastOrderCode = HttpContext.Session.GetString(LastOrderSessionKey);
        var isOwner = !string.IsNullOrEmpty(userId) && order.UserId == userId;
        var isSessionOrder = string.Equals(lastOrderCode, order.OrderCode, StringComparison.OrdinalIgnoreCase);

        if (!isOwner && !isSessionOrder && !User.IsInRole(AppRoles.Admin) && !User.IsInRole(AppRoles.Staff))
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["Hotline"] = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686");
        ViewData["BankName"] = await _settingService.GetValueAsync(SettingKeys.BankName, "Vietcombank");
        ViewData["BankAccountNumber"] = await _settingService.GetValueAsync(SettingKeys.BankAccountNumber, "0071001288686");
        ViewData["BankAccountHolder"] = await _settingService.GetValueAsync(SettingKeys.BankAccountHolder, "CONG TY TNHH BEP THAN BBQ");

        return View(order);
    }

    private (string? UserId, string SessionId) ResolveOwner()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var sessionId = CartSessionHelper.TryGetCartSessionId(HttpContext) ?? string.Empty;
        return (userId, sessionId);
    }

    private async Task PopulateSummaryAsync(CheckoutViewModel model, List<CartItem> items)
    {
        var subTotal = items.Sum(i => i.Dish.Price * i.Quantity);
        var pricing = await _orderService.CalculatePricingAsync(subTotal, model.OrderType, model.VoucherCode);

        model.Items = items;
        model.SubTotal = pricing.SubTotal;
        model.ShippingFee = pricing.ShippingFee;
        model.DefaultShippingFee = await _settingService.GetDecimalAsync(SettingKeys.DefaultShippingFee, 30000);
        model.FreeShippingThreshold = pricing.FreeShippingThreshold;
        model.DiscountAmount = pricing.DiscountAmount;
        model.TotalAmount = pricing.TotalAmount;
        model.VoucherCode = pricing.VoucherValid ? pricing.AppliedVoucherCode : model.VoucherCode;

        model.RestaurantAddress = await _settingService.GetValueAsync(SettingKeys.Address, "128 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh");
        model.Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686");
        model.BankName = await _settingService.GetValueAsync(SettingKeys.BankName, "Vietcombank");
        model.BankAccountNumber = await _settingService.GetValueAsync(SettingKeys.BankAccountNumber, "0071001288686");
        model.BankAccountHolder = await _settingService.GetValueAsync(SettingKeys.BankAccountHolder, "CONG TY TNHH BEP THAN BBQ");
    }
}
