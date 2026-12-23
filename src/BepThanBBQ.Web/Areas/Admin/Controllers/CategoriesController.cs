using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class CategoriesController : Controller
{
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Include(c => c.Dishes)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Id)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var nextOrder = (await _context.Categories.CountAsync()) + 1;
        return View(new CategoryFormVm { DisplayOrder = nextOrder, IsActive = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormVm model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var slug = await GenerateUniqueSlugAsync(model.Name);
        var entity = new Category
        {
            Name = model.Name.Trim(),
            Slug = slug,
            Description = model.Description?.Trim(),
            DisplayOrder = model.DisplayOrder,
            IsActive = model.IsActive,
            CreatedAt = VnTime.Now
        };

        await _context.Categories.AddAsync(entity);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Đã tạo danh mục '{entity.Name}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var cat = await _context.Categories.FindAsync(id);
        if (cat is null) return NotFound();

        return View(new CategoryFormVm
        {
            Id = cat.Id,
            Name = cat.Name,
            Description = cat.Description,
            DisplayOrder = cat.DisplayOrder,
            IsActive = cat.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoryFormVm model)
    {
        var cat = await _context.Categories.FindAsync(model.Id);
        if (cat is null) return NotFound();

        if (!ModelState.IsValid) return View(model);

        if (!string.Equals(cat.Name, model.Name.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            cat.Slug = await GenerateUniqueSlugAsync(model.Name, cat.Id);
        }

        cat.Name = model.Name.Trim();
        cat.Description = model.Description?.Trim();
        cat.DisplayOrder = model.DisplayOrder;
        cat.IsActive = model.IsActive;
        cat.UpdatedAt = VnTime.Now;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật danh mục '{cat.Name}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var cat = await _context.Categories.FindAsync(id);
        if (cat is null) return NotFound();

        var dishCount = await _context.Dishes.CountAsync(d => d.CategoryId == id);
        if (dishCount > 0)
        {
            TempData["Error"] = $"Không thể xóa '{cat.Name}' vì đang có {dishCount} món ăn thuộc danh mục này.";
            return RedirectToAction(nameof(Index));
        }

        _context.Categories.Remove(cat);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa danh mục '{cat.Name}'.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> GenerateUniqueSlugAsync(string name, int? excludeId = null)
    {
        var baseSlug = SlugHelper.ToSlug(name);
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = "danh-muc";

        var slug = baseSlug;
        var i = 2;
        while (await _context.Categories.AnyAsync(c => c.Slug == slug && (!excludeId.HasValue || c.Id != excludeId.Value)))
        {
            slug = $"{baseSlug}-{i++}";
        }
        return slug;
    }
}
