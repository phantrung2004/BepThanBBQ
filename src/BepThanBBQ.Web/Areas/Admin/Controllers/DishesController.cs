using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class DishesController : Controller
{
    private const int PageSize = 10;
    private readonly ApplicationDbContext _context;
    private readonly IFileUploadService _fileUploadService;

    public DishesController(ApplicationDbContext context, IFileUploadService fileUploadService)
    {
        _context = context;
        _fileUploadService = fileUploadService;
    }

    public async Task<IActionResult> Index(int? categoryId, string? search, string? availability, int page = 1)
    {
        var query = _context.Dishes
            .AsNoTracking()
            .Include(d => d.Category)
            .AsQueryable();

        if (categoryId.HasValue)
        {
            query = query.Where(d => d.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(d => d.Name.Contains(term));
        }

        query = availability switch
        {
            "available" => query.Where(d => d.IsAvailable && d.IsActive),
            "unavailable" => query.Where(d => !d.IsAvailable || !d.IsActive),
            _ => query
        };

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        var currentPage = Math.Clamp(page, 1, totalPages);

        var dishes = await query
            .OrderBy(d => d.DisplayOrder)
            .ThenByDescending(d => d.Id)
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var model = new DishListAdminVm
        {
            Dishes = dishes,
            Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync(),
            CategoryId = categoryId,
            Search = search,
            Availability = availability,
            CurrentPage = currentPage,
            TotalPages = totalPages,
            TotalItems = totalItems
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new DishFormVm
        {
            Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync(),
            IsAvailable = true,
            IsActive = true,
            DisplayOrder = (await _context.Dishes.CountAsync()) + 1
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DishFormVm model)
    {
        if (model.OriginalPrice.HasValue && model.OriginalPrice.Value <= model.Price)
        {
            ModelState.AddModelError(nameof(model.OriginalPrice), "Giá gốc phải lớn hơn giá bán hiện tại.");
        }

        if (!ModelState.IsValid)
        {
            model.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
            return View(model);
        }

        var imageUrl = "/images/dishes/dish-combo.jpg";
        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            try
            {
                imageUrl = await _fileUploadService.UploadImageAsync(model.ImageFile, "dishes");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
                model.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
                return View(model);
            }
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            imageUrl = model.ImageUrl.Trim();
        }

        var dish = new Dish
        {
            CategoryId = model.CategoryId,
            Name = model.Name.Trim(),
            Slug = await GenerateUniqueSlugAsync(model.Name),
            ShortDescription = model.ShortDescription?.Trim(),
            Description = model.Description?.Trim(),
            Price = model.Price,
            OriginalPrice = model.OriginalPrice,
            ImageUrl = imageUrl,
            ServingSize = model.ServingSize?.Trim(),
            SpiceLevel = model.SpiceLevel,
            IsFeatured = model.IsFeatured,
            IsBestSeller = model.IsBestSeller,
            IsNew = model.IsNew,
            IsAvailable = model.IsAvailable,
            IsActive = model.IsActive,
            DisplayOrder = model.DisplayOrder,
            CreatedAt = VnTime.Now
        };

        await _context.Dishes.AddAsync(dish);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Đã thêm món '{dish.Name}' thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var dish = await _context.Dishes.FindAsync(id);
        if (dish is null)
        {
            return NotFound();
        }

        var model = new DishFormVm
        {
            Id = dish.Id,
            CategoryId = dish.CategoryId,
            Name = dish.Name,
            ShortDescription = dish.ShortDescription,
            Description = dish.Description,
            Price = dish.Price,
            OriginalPrice = dish.OriginalPrice,
            ImageUrl = dish.ImageUrl,
            ServingSize = dish.ServingSize,
            SpiceLevel = dish.SpiceLevel,
            IsFeatured = dish.IsFeatured,
            IsBestSeller = dish.IsBestSeller,
            IsNew = dish.IsNew,
            IsAvailable = dish.IsAvailable,
            IsActive = dish.IsActive,
            DisplayOrder = dish.DisplayOrder,
            Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DishFormVm model)
    {
        var dish = await _context.Dishes.FindAsync(model.Id);
        if (dish is null)
        {
            return NotFound();
        }

        if (model.OriginalPrice.HasValue && model.OriginalPrice.Value <= model.Price)
        {
            ModelState.AddModelError(nameof(model.OriginalPrice), "Giá gốc phải lớn hơn giá bán hiện tại.");
        }

        if (!ModelState.IsValid)
        {
            model.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
            return View(model);
        }

        if (model.ImageFile is not null && model.ImageFile.Length > 0)
        {
            try
            {
                var uploaded = await _fileUploadService.UploadImageAsync(model.ImageFile, "dishes");
                _fileUploadService.DeleteImage(dish.ImageUrl);
                dish.ImageUrl = uploaded;
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.ImageFile), ex.Message);
                model.Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.DisplayOrder).ToListAsync();
                return View(model);
            }
        }

        if (!string.Equals(dish.Name, model.Name.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            dish.Slug = await GenerateUniqueSlugAsync(model.Name, dish.Id);
        }

        dish.CategoryId = model.CategoryId;
        dish.Name = model.Name.Trim();
        dish.ShortDescription = model.ShortDescription?.Trim();
        dish.Description = model.Description?.Trim();
        dish.Price = model.Price;
        dish.OriginalPrice = model.OriginalPrice;
        dish.ServingSize = model.ServingSize?.Trim();
        dish.SpiceLevel = model.SpiceLevel;
        dish.IsFeatured = model.IsFeatured;
        dish.IsBestSeller = model.IsBestSeller;
        dish.IsNew = model.IsNew;
        dish.IsAvailable = model.IsAvailable;
        dish.IsActive = model.IsActive;
        dish.DisplayOrder = model.DisplayOrder;
        dish.UpdatedAt = VnTime.Now;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật món '{dish.Name}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAvailability(int id)
    {
        var dish = await _context.Dishes.FindAsync(id);
        if (dish is not null)
        {
            dish.IsAvailable = !dish.IsAvailable;
            dish.UpdatedAt = VnTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Món '{dish.Name}' đã chuyển sang trạng thái {(dish.IsAvailable ? "Còn món" : "Tạm hết")}.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var dish = await _context.Dishes.FindAsync(id);
        if (dish is null)
        {
            return NotFound();
        }

        var hasOrders = await _context.OrderItems.AnyAsync(oi => oi.DishId == id);
        if (hasOrders)
        {
            dish.IsActive = false;
            dish.IsAvailable = false;
            dish.UpdatedAt = VnTime.Now;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Món '{dish.Name}' đã từng có trong đơn hàng nên được ẩn khỏi thực đơn.";
        }
        else
        {
            _fileUploadService.DeleteImage(dish.ImageUrl);
            _context.Dishes.Remove(dish);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Đã xóa món '{dish.Name}'.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<string> GenerateUniqueSlugAsync(string name, int? excludeId = null)
    {
        var baseSlug = SlugHelper.ToSlug(name);
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = "mon-nuong";

        var slug = baseSlug;
        var i = 2;
        while (await _context.Dishes.AnyAsync(d => d.Slug == slug && (!excludeId.HasValue || d.Id != excludeId.Value)))
        {
            slug = $"{baseSlug}-{i++}";
        }
        return slug;
    }
}
