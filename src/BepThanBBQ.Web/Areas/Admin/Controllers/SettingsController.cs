using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin")]
public class SettingsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ISettingService _settingService;

    public SettingsController(ApplicationDbContext context, ISettingService settingService)
    {
        _context = context;
        _settingService = settingService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new SettingsAdminViewModel
        {
            Settings = await _context.SystemSettings.AsNoTracking().OrderBy(s => s.Group).ThenBy(s => s.Id).ToListAsync(),
            ContactMessages = await _context.ContactMessages.AsNoTracking().OrderByDescending(m => m.CreatedAt).Take(15).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Dictionary<string, string> values)
    {
        if (values is not null && values.Count > 0)
        {
            var settings = await _context.SystemSettings.ToListAsync();
            var now = VnTime.Now;
            foreach (var setting in settings)
            {
                if (values.TryGetValue(setting.Key, out var newVal))
                {
                    setting.Value = (newVal ?? string.Empty).Trim();
                    setting.UpdatedAt = now;
                }
            }
            await _context.SaveChangesAsync();
            _settingService.InvalidateCache();
            TempData["Success"] = "Đã lưu toàn bộ cài đặt hệ thống.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkContactRead(int id)
    {
        var msg = await _context.ContactMessages.FindAsync(id);
        if (msg is not null)
        {
            msg.IsRead = true;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã đánh dấu tin nhắn liên hệ là đã đọc.";
        }
        return RedirectToAction(nameof(Index));
    }
}
