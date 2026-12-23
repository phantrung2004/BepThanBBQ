using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.ViewModels.Contact;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BepThanBBQ.Web.Controllers;

public class ContactController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ISettingService _settingService;

    public ContactController(ApplicationDbContext context, ISettingService settingService)
    {
        _context = context;
        _settingService = settingService;
    }

    [HttpGet("/lien-he")]
    public async Task<IActionResult> Index()
    {
        var model = new ContactFormViewModel();
        await PopulateRestaurantInfoAsync(model);
        return View(model);
    }

    [HttpPost("/lien-he")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateRestaurantInfoAsync(model);
            return View(model);
        }

        var entity = new ContactMessage
        {
            FullName = model.FullName.Trim(),
            Email = model.Email.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(model.PhoneNumber) ? null : model.PhoneNumber.Trim(),
            Subject = model.Subject.Trim(),
            Message = model.Message.Trim(),
            IsRead = false,
            CreatedAt = VnTime.Now
        };

        await _context.ContactMessages.AddAsync(entity);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Cảm ơn bạn! Tin nhắn liên hệ đã được gửi thành công. Chúng tôi sẽ phản hồi sớm nhất.";
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateRestaurantInfoAsync(ContactFormViewModel model)
    {
        model.RestaurantName = await _settingService.GetValueAsync(SettingKeys.RestaurantName, "BẾP THAN BBQ");
        model.Address = await _settingService.GetValueAsync(SettingKeys.Address, "128 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh");
        model.Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686");
        model.RestaurantEmail = await _settingService.GetValueAsync(SettingKeys.Email, "lienhe@bepthanbbq.vn");
        model.OpeningHours = await _settingService.GetValueAsync(SettingKeys.OpeningHours, "10:30 - 22:30 hằng ngày");
        model.MapEmbedUrl = await _settingService.GetValueAsync(SettingKeys.MapEmbedUrl, "https://www.google.com/maps?q=128+Nguyen+Hue+Quan+1+TP+HCM&output=embed");
    }
}
