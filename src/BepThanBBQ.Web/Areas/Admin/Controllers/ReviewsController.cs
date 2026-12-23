using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BepThanBBQ.Web.Areas.Admin.Controllers;
[Area("Admin"), Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = AppRoles.AdminOrStaff)]
public class ReviewsController(ApplicationDbContext db) : Controller
{
    public async Task<IActionResult> Index(string? search, bool? visible, int page = 1)
    {
        var q = db.DishReviews.AsNoTracking().Include(r => r.Dish).Include(r => r.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(r => r.Dish.Name.Contains(search) || r.User.FullName.Contains(search) || r.Comment.Contains(search));
        if (visible.HasValue) q = q.Where(r => r.IsVisible == visible.Value);
        var total = await q.CountAsync(); var pages = Math.Max(1, (int)Math.Ceiling(total / 20.0)); page = Math.Clamp(page, 1, pages);
        ViewBag.Page = page; ViewBag.Pages = pages; ViewBag.Search = search; ViewBag.Visible = visible;
        return View(await q.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Skip((page-1)*20).Take(20).ToListAsync());
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SetVisibility(int id, bool visible)
    {
        var r = await db.DishReviews.FindAsync(id); if (r == null) return NotFound();
        r.IsVisible = visible; await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
}
