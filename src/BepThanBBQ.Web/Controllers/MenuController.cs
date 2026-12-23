using System.Security.Claims;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Models.ViewModels.Menu;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Controllers;

public class MenuController : Controller
{
    private const int PageSize = 9;
    private readonly ApplicationDbContext _context;
    private readonly ISettingService _settingService;

    public MenuController(ApplicationDbContext context, ISettingService settingService)
    {
        _context = context;
        _settingService = settingService;
    }

    [HttpGet("/thuc-don")]
    public async Task<IActionResult> Index(
        string? category,
        string? search,
        string? tag,
        string? priceRange,
        string? sort,
        int page = 1)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ToListAsync();

        var query = _context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Where(d => d.IsActive && d.Category.IsActive);

        string? activeCategoryName = null;
        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCat = category.Trim().ToLowerInvariant();
            query = query.Where(d => d.Category.Slug == normalizedCat);
            activeCategoryName = categories.FirstOrDefault(c => c.Slug == normalizedCat)?.Name;
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(d =>
                d.Name.Contains(term) ||
                (d.ShortDescription != null && d.ShortDescription.Contains(term)));
        }

        query = tag switch
        {
            "bestseller" => query.Where(d => d.IsBestSeller),
            "featured" => query.Where(d => d.IsFeatured),
            "new" => query.Where(d => d.IsNew),
            _ => query
        };

        query = priceRange switch
        {
            "under150" => query.Where(d => d.Price < 150000),
            "150to300" => query.Where(d => d.Price >= 150000 && d.Price <= 300000),
            "over300" => query.Where(d => d.Price > 300000),
            _ => query
        };

        query = sort switch
        {
            "price_asc" => query.OrderBy(d => d.Price).ThenBy(d => d.DisplayOrder),
            "price_desc" => query.OrderByDescending(d => d.Price).ThenBy(d => d.DisplayOrder),
            "newest" => query.OrderByDescending(d => d.IsNew).ThenByDescending(d => d.CreatedAt),
            _ => query.OrderByDescending(d => d.IsBestSeller).ThenBy(d => d.DisplayOrder)
        };

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        var currentPage = Math.Clamp(page, 1, totalPages);

        var dishes = await query
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var model = new MenuIndexViewModel
        {
            Categories = categories,
            Dishes = dishes,
            ActiveCategorySlug = category,
            ActiveCategoryName = activeCategoryName,
            Search = search,
            Tag = tag,
            PriceRange = priceRange,
            Sort = sort,
            CurrentPage = currentPage,
            TotalPages = totalPages,
            TotalItems = totalItems
        };

        return View(model);
    }

    [HttpGet("/thuc-don/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        var dish = await _context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Include(d => d.DishImages.OrderBy(i => i.DisplayOrder))
            .FirstOrDefaultAsync(d => d.Slug == slug && d.IsActive);

        if (dish is null)
        {
            return NotFound();
        }

        var gallery = new List<string>();
        if (!string.IsNullOrWhiteSpace(dish.ImageUrl))
        {
            gallery.Add(dish.ImageUrl);
        }
        gallery.AddRange(dish.DishImages.Select(i => i.ImageUrl).Where(u => !string.IsNullOrWhiteSpace(u)));
        if (gallery.Count == 0)
        {
            gallery.Add("/images/dishes/dish-combo.jpg");
        }

        var related = await _context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .Where(d => d.IsActive && d.Id != dish.Id && d.CategoryId == dish.CategoryId)
            .OrderByDescending(d => d.IsBestSeller)
            .ThenBy(d => d.DisplayOrder)
            .Take(4)
            .ToListAsync();

        if (related.Count < 4)
        {
            var excludeIds = related.Select(r => r.Id).Append(dish.Id).ToList();
            var more = await _context.Dishes
                .AsNoTracking()
                .Include(d => d.Category)
                .Where(d => d.IsActive && !excludeIds.Contains(d.Id))
                .OrderByDescending(d => d.IsBestSeller)
                .Take(4 - related.Count)
                .ToListAsync();
            related.AddRange(more);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var reviews = _context.DishReviews.AsNoTracking().Where(r => r.DishId == dish.Id && r.IsVisible);
        var model = new DishDetailViewModel
        {
            Dish = dish,
            Reviews = await reviews.Include(r => r.User).OrderByDescending(r => r.CreatedAt).Take(30).ToListAsync(),
            ReviewCount = await reviews.CountAsync(),
            AverageRating = await reviews.AverageAsync(r => (double?)r.Rating) ?? 0,
            CanReview = userId != null && await _context.OrderItems.AnyAsync(i => i.DishId == dish.Id && i.Order.UserId == userId && i.Order.Status == OrderStatus.Completed),
            OwnReview = userId == null ? null : await _context.DishReviews.AsNoTracking().FirstOrDefaultAsync(r => r.DishId == dish.Id && r.UserId == userId),
            GalleryImages = gallery.Distinct().ToList(),
            RelatedDishes = related,
            Hotline = await _settingService.GetValueAsync(SettingKeys.Hotline, "1900 8686")
        };

        return View(model);
    }
}
