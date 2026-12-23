using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class OrdersController : Controller
{
    private const int PageSize = 12;
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(OrderStatus? status, DateOnly? fromDate, DateOnly? toDate, string? search, int page = 1)
    {
        var query = _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        if (fromDate.HasValue)
        {
            var start = fromDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(o => o.CreatedAt >= start);
        }

        if (toDate.HasValue)
        {
            var end = toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
            query = query.Where(o => o.CreatedAt < end);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(o => o.OrderCode.Contains(term) || o.CustomerName.Contains(term) || o.PhoneNumber.Contains(term));
        }

        var totalItems = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalItems / (double)PageSize));
        var currentPage = Math.Clamp(page, 1, totalPages);

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((currentPage - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var model = new OrderListAdminVm
        {
            Orders = orders,
            Status = status,
            FromDate = fromDate,
            ToDate = toDate,
            Search = search,
            CurrentPage = currentPage,
            TotalPages = totalPages,
            TotalItems = totalItems
        };

        return View(model);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Details(int id)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int orderId, OrderStatus? status, string? adminNote)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var order = await _context.Orders.FindAsync(orderId);
        if (order is null) return NotFound();
        if (!ModelState.IsValid || !status.HasValue || !Enum.IsDefined(status.Value) || adminNote?.Length > 500)
        {
            TempData["Error"] = "Trạng thái đơn hàng hoặc ghi chú không hợp lệ.";
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
        var next = status.Value;
        bool allowed = DisplayFormatHelper.CanChangeOrderStatus(order.Status, next, order.PaymentStatus);
        if (!allowed)
        {
            TempData["Error"] = next == OrderStatus.Cancelled && order.PaymentStatus == PaymentStatus.Paid
                ? "Đơn đã thanh toán. Hãy hoàn tiền thực tế và xác nhận hoàn tiền trước khi hủy."
                : "Không thể chuyển lùi trạng thái hoặc mở lại đơn đã hoàn tất/đã hủy.";
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
        if (order.Status != OrderStatus.Cancelled && next == OrderStatus.Cancelled && order.PromotionId.HasValue)
        {
            var promo = await _context.Promotions.FindAsync(order.PromotionId.Value);
            if (promo != null && promo.UsedCount > 0) promo.UsedCount--;
        }
        order.Status = next;
        order.AdminNote = adminNote?.Trim();
        order.UpdatedAt = VnTime.Now;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = $"Đã cập nhật đơn hàng {order.OrderCode}.";
        return RedirectToAction(nameof(Details), new { id = orderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePayment(int orderId, PaymentStatus? paymentStatus)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var order = await _context.Orders.FindAsync(orderId);
        if (order is null) return NotFound();
        if (!ModelState.IsValid || !paymentStatus.HasValue || !Enum.IsDefined(paymentStatus.Value))
        {
            TempData["Error"] = "Trạng thái thanh toán không hợp lệ.";
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
        var next = paymentStatus.Value;
        bool allowed = next == order.PaymentStatus
            || (order.PaymentStatus == PaymentStatus.Unpaid && next == PaymentStatus.Paid && order.Status != OrderStatus.Cancelled)
            || (order.PaymentStatus == PaymentStatus.Paid && next == PaymentStatus.Refunded);
        if (!allowed)
        {
            TempData["Error"] = "Không thể cập nhật thanh toán theo lựa chọn này. Không thể xác nhận tiền cho đơn đã hủy hoặc chuyển ngược giao dịch đã hoàn tiền.";
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
        order.PaymentStatus = next;
        order.UpdatedAt = VnTime.Now;
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = $"Đã cập nhật thanh toán đơn hàng {order.OrderCode}.";
        return RedirectToAction(nameof(Details), new { id = orderId });
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null) return NotFound();
        return View(order);
    }
}
