using System.Diagnostics;
using System.Text;
using System.Xml.Linq;
using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models;
using BepThanBBQ.Web.Models.ViewModels.Home;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ISettingService _settingService;

    public HomeController(ApplicationDbContext context, ISettingService settingService)
    {
        _context = context;
        _settingService = settingService;
    }

    public async Task<IActionResult> Index()
    {
        var now = VnTime.Now;

        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategorySummaryVm
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                DishCount = c.Dishes.Count(d => d.IsActive)
            })
            .ToListAsync();

        var bestSellerDishes = await _context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Where(d => d.IsActive && (d.IsBestSeller || d.IsFeatured))
            .OrderByDescending(d => d.IsBestSeller)
            .ThenBy(d => d.DisplayOrder)
            .Take(8)
            .ToListAsync();

        var comboDishes = await _context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Where(d => d.IsActive && d.Category.Slug == "combo-tiec-nuong")
            .OrderBy(d => d.DisplayOrder)
            .Take(3)
            .ToListAsync();

        var activePromotions = await _context.Promotions
            .AsNoTracking()
            .Where(p => p.IsActive && p.IsPublic && p.StartDate <= now && p.EndDate >= now)
            .OrderByDescending(p => p.CreatedAt)
            .Take(3)
            .ToListAsync();

        var model = new HomeViewModel
        {
            RestaurantName = await _settingService.GetValueAsync(SettingKeys.RestaurantName, "BẾP THAN BBQ"),
            Slogan = await _settingService.GetValueAsync(SettingKeys.Slogan, "Nướng ngon – Tròn vị Việt"),
            Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686"),
            Address = await _settingService.GetValueAsync(SettingKeys.Address, "128 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh"),
            OpeningHours = await _settingService.GetValueAsync(SettingKeys.OpeningHours, "10:30 - 22:30 hằng ngày"),
            TotalDishes = await _context.Dishes.CountAsync(d => d.IsActive),
            TotalTables = await _context.DiningTables.CountAsync(t => t.IsActive),
            Categories = categories,
            BestSellerDishes = bestSellerDishes,
            ComboDishes = comboDishes,
            ActivePromotions = activePromotions
        };

        return View(model);
    }

    [HttpGet("/gioi-thieu")]
    public async Task<IActionResult> About()
    {
        var model = new AboutViewModel
        {
            RestaurantName = await _settingService.GetValueAsync(SettingKeys.RestaurantName, "BẾP THAN BBQ"),
            Slogan = await _settingService.GetValueAsync(SettingKeys.Slogan, "Nướng ngon – Tròn vị Việt"),
            Address = await _settingService.GetValueAsync(SettingKeys.Address, "128 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh"),
            Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686"),
            OpeningHours = await _settingService.GetValueAsync(SettingKeys.OpeningHours, "10:30 - 22:30 hằng ngày"),
            DishCount = await _context.Dishes.CountAsync(d => d.IsActive),
            CategoryCount = await _context.Categories.CountAsync(c => c.IsActive),
            TableCount = await _context.DiningTables.CountAsync(t => t.IsActive)
        };

        return View(model);
    }

    public IActionResult Privacy() => View();

    [HttpGet("/sitemap.xml")]
    [ResponseCache(Duration = 3600)]
    public async Task<IActionResult> Sitemap()
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        var urls = new List<string>
        {
            $"{baseUrl}/",
            $"{baseUrl}/thuc-don",
            $"{baseUrl}/dat-ban",
            $"{baseUrl}/khuyen-mai",
            $"{baseUrl}/gioi-thieu",
            $"{baseUrl}/lien-he"
        };

        var dishSlugs = await _context.Dishes
            .AsNoTracking()
            .Where(d => d.IsActive)
            .Select(d => d.Slug)
            .ToListAsync();

        urls.AddRange(dishSlugs.Select(slug => $"{baseUrl}/thuc-don/{slug}"));

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(ns + "urlset",
                urls.Select(u => new XElement(ns + "url", new XElement(ns + "loc", u)))
            )
        );

        return Content(doc.ToString(), "application/xml", Encoding.UTF8);
    }

    [Route("/Home/StatusCode")]
    [IgnoreAntiforgeryToken]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult HttpStatusCodeHandler(int code)
    {
        if (code == 404)
        {
            Response.StatusCode = 404;
            return View("NotFound");
        }

        return View("Error", new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
