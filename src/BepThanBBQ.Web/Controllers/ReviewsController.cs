using System.Security.Claims;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BepThanBBQ.Web.Controllers;
[Authorize]
public class ReviewsController(ApplicationDbContext db) : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(int dishId, int rating, string? comment)
    {
        var dish = await db.Dishes.FirstOrDefaultAsync(d => d.Id == dishId && d.IsActive);
        if (dish == null) return NotFound();
        var uid = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uid == null) return Challenge();
        if (!await db.OrderItems.AnyAsync(i => i.DishId == dishId && i.Order.UserId == uid && i.Order.Status == OrderStatus.Completed)) return Forbid();
        comment = comment?.Trim();
        if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment) || comment.Length > 1000)
        { TempData["ReviewMessage"] = "Vui lòng chọn 1–5 sao và nhập bình luận tối đa 1000 ký tự."; return RedirectToAction("Details", "Menu", new { slug = dish.Slug }); }
        var review = await db.DishReviews.FirstOrDefaultAsync(r => r.DishId == dishId && r.UserId == uid);
        if (review == null) { review = new DishReview { DishId = dishId, UserId = uid }; db.DishReviews.Add(review); }
        review.Rating = rating; review.Comment = comment; review.CreatedAt = VnTime.Now;
        try { await db.SaveChangesAsync(); TempData["ReviewMessage"] = "Đã lưu đánh giá của bạn."; }
        catch (DbUpdateException) { TempData["ReviewMessage"] = "Không lưu được đánh giá. Vui lòng tải lại trang và thử lại."; }
        return RedirectToAction("Details", "Menu", new { slug = dish.Slug });
    }
}
