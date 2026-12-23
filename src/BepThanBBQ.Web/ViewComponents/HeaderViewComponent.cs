using System.Security.Claims;
using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BepThanBBQ.Web.ViewComponents;

public class HeaderViewModel
{
    public string RestaurantName { get; set; } = "BẾP THAN BBQ";
    public string Hotline { get; set; } = "1900 8686";
    public int CartCount { get; set; }
    public bool IsAuthenticated { get; set; }
    public string? UserName { get; set; }
    public bool IsAdminOrStaff { get; set; }
    public string CurrentController { get; set; } = string.Empty;
    public string CurrentAction { get; set; } = string.Empty;
}

public class HeaderViewComponent : ViewComponent
{
    private readonly ISettingService _settingService;
    private readonly ICartService _cartService;

    public HeaderViewComponent(ISettingService settingService, ICartService cartService)
    {
        _settingService = settingService;
        _cartService = cartService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        var sessionId = CartSessionHelper.TryGetCartSessionId(HttpContext) ?? string.Empty;

        var cartCount = (!string.IsNullOrEmpty(userId) || !string.IsNullOrEmpty(sessionId))
            ? await _cartService.GetTotalQuantityAsync(userId, sessionId)
            : 0;

        var model = new HeaderViewModel
        {
            RestaurantName = await _settingService.GetValueAsync(SettingKeys.RestaurantName, "BẾP THAN BBQ"),
            Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686"),
            CartCount = cartCount,
            IsAuthenticated = User.Identity?.IsAuthenticated == true,
            UserName = User.Identity?.Name,
            IsAdminOrStaff = UserClaimsPrincipal.IsInRole(AppRoles.Admin) || UserClaimsPrincipal.IsInRole(AppRoles.Staff),
            CurrentController = RouteData.Values["controller"]?.ToString() ?? string.Empty,
            CurrentAction = RouteData.Values["action"]?.ToString() ?? string.Empty
        };

        return View(model);
    }
}
