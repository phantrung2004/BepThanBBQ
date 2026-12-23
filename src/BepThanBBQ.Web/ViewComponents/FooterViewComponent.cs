using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BepThanBBQ.Web.ViewComponents;

public class FooterViewModel
{
    public string RestaurantName { get; set; } = "BẾP THAN BBQ";
    public string Slogan { get; set; } = "Nướng ngon – Tròn vị Việt";
    public string Hotline { get; set; } = "1900 8686";
    public string Email { get; set; } = "lienhe@bepthanbbq.vn";
    public string Address { get; set; } = string.Empty;
    public string OpeningHours { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = "#";
    public string InstagramUrl { get; set; } = "#";
    public string TiktokUrl { get; set; } = "#";
}

public class FooterViewComponent : ViewComponent
{
    private readonly ISettingService _settingService;

    public FooterViewComponent(ISettingService settingService)
    {
        _settingService = settingService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new FooterViewModel
        {
            RestaurantName = await _settingService.GetValueAsync(SettingKeys.RestaurantName, "BẾP THAN BBQ"),
            Slogan = await _settingService.GetValueAsync(SettingKeys.Slogan, "Nướng ngon – Tròn vị Việt"),
            Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686"),
            Email = await _settingService.GetValueAsync(SettingKeys.Email, "lienhe@bepthanbbq.vn"),
            Address = await _settingService.GetValueAsync(SettingKeys.Address, "128 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh"),
            OpeningHours = await _settingService.GetValueAsync(SettingKeys.OpeningHours, "10:30 - 22:30 hằng ngày"),
            FacebookUrl = await _settingService.GetValueAsync(SettingKeys.FacebookUrl, "#"),
            InstagramUrl = await _settingService.GetValueAsync(SettingKeys.InstagramUrl, "#"),
            TiktokUrl = await _settingService.GetValueAsync(SettingKeys.TiktokUrl, "#")
        };

        return View(model);
    }
}
