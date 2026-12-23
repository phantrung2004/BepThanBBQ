using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.ViewModels.Promotion;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Controllers;

public class PromotionController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ISettingService _settingService;

    public PromotionController(ApplicationDbContext context, ISettingService settingService)
    {
        _context = context;
        _settingService = settingService;
    }

    [HttpGet("/khuyen-mai")]
    public async Task<IActionResult> Index()
    {
        var now = VnTime.Now;
        var promotions = await _context.Promotions
            .AsNoTracking()
            .Where(p => p.IsActive && p.IsPublic && p.EndDate >= now)
            .OrderBy(p => p.EndDate)
            .ToListAsync();

        var model = new PromotionIndexViewModel
        {
            RestaurantName = await _settingService.GetValueAsync(SettingKeys.RestaurantName, "BẾP THAN BBQ"),
            Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686"),
            ActivePromotions = promotions
        };

        return View(model);
    }
}
