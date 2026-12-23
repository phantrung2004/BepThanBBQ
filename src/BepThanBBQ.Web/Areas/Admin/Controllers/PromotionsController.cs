using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class PromotionsController : Controller
{
    private readonly ApplicationDbContext _context;

    public PromotionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var promos = await _context.Promotions
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        return View(promos);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var now = VnTime.Now;
        return View(new PromotionFormVm
        {
            StartDate = now.Date,
            EndDate = now.Date.AddMonths(1),
            DiscountType = DiscountType.Percentage,
            DiscountValue = 10,
            IsPublic = true,
            IsActive = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PromotionFormVm model)
    {
        ValidatePromotion(model);
        var normalizedCode = (model.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (await _context.Promotions.AnyAsync(p => p.Code == normalizedCode))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã khuyến mãi này đã tồn tại.");
        }

        if (!ModelState.IsValid) return View(model);

        var entity = new Promotion
        {
            Code = normalizedCode,
            Title = model.Title.Trim(),
            Description = model.Description?.Trim(),
            DiscountType = model.DiscountType,
            DiscountValue = model.DiscountValue,
            MaxDiscountAmount = model.MaxDiscountAmount,
            MinOrderAmount = model.MinOrderAmount,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            UsageLimit = model.UsageLimit,
            IsPublic = model.IsPublic,
            IsActive = model.IsActive,
            CreatedAt = VnTime.Now
        };

        await _context.Promotions.AddAsync(entity);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Đã tạo mã khuyến mãi '{entity.Code}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var promo = await _context.Promotions.FindAsync(id);
        if (promo is null) return NotFound();

        return View(new PromotionFormVm
        {
            Id = promo.Id,
            Code = promo.Code,
            Title = promo.Title,
            Description = promo.Description,
            DiscountType = promo.DiscountType,
            DiscountValue = promo.DiscountValue,
            MaxDiscountAmount = promo.MaxDiscountAmount,
            MinOrderAmount = promo.MinOrderAmount,
            StartDate = promo.StartDate,
            EndDate = promo.EndDate,
            UsageLimit = promo.UsageLimit,
            IsPublic = promo.IsPublic,
            IsActive = promo.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(PromotionFormVm model)
    {
        var promo = await _context.Promotions.FindAsync(model.Id);
        if (promo is null) return NotFound();

        ValidatePromotion(model);
        var normalizedCode = (model.Code ?? string.Empty).Trim().ToUpperInvariant();
        if (await _context.Promotions.AnyAsync(p => p.Code == normalizedCode && p.Id != promo.Id))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã khuyến mãi này đã được sử dụng.");
        }

        if (!ModelState.IsValid) return View(model);

        promo.Code = normalizedCode;
        promo.Title = model.Title.Trim();
        promo.Description = model.Description?.Trim();
        promo.DiscountType = model.DiscountType;
        promo.DiscountValue = model.DiscountValue;
        promo.MaxDiscountAmount = model.MaxDiscountAmount;
        promo.MinOrderAmount = model.MinOrderAmount;
        promo.StartDate = model.StartDate;
        promo.EndDate = model.EndDate;
        promo.UsageLimit = model.UsageLimit;
        promo.IsPublic = model.IsPublic;
        promo.IsActive = model.IsActive;

        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã cập nhật mã khuyến mãi '{promo.Code}'.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var promo = await _context.Promotions.FindAsync(id);
        if (promo is not null)
        {
            promo.IsActive = !promo.IsActive;
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Mã '{promo.Code}' đã chuyển sang {(promo.IsActive ? "Kích hoạt" : "Tạm dừng")}.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var promo = await _context.Promotions.FindAsync(id);
        if (promo is null) return NotFound();

        _context.Promotions.Remove(promo);
        await _context.SaveChangesAsync();
        TempData["Success"] = $"Đã xóa mã khuyến mãi '{promo.Code}'.";
        return RedirectToAction(nameof(Index));
    }

    private void ValidatePromotion(PromotionFormVm model)
    {
        if (model.EndDate <= model.StartDate)
        {
            ModelState.AddModelError(nameof(model.EndDate), "Ngày kết thúc phải sau ngày bắt đầu.");
        }

        if (model.DiscountType == DiscountType.Percentage && (model.DiscountValue <= 0 || model.DiscountValue > 100))
        {
            ModelState.AddModelError(nameof(model.DiscountValue), "Giảm theo phần trăm phải từ 1% đến 100%.");
        }
    }
}
