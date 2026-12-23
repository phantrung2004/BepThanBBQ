using System.Text;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;

    public ReportsController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(DateOnly? fromDate, DateOnly? toDate)
    {
        var model = await BuildReportAsync(fromDate, toDate);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv(DateOnly? fromDate, DateOnly? toDate)
    {
        var report = await BuildReportAsync(fromDate, toDate);
        var start = report.FromDate.ToDateTime(TimeOnly.MinValue);
        var end = report.ToDate.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.CreatedAt >= start && o.CreatedAt < end)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("MaDon,NgayTao,KhachHang,DienThoai,HinhThuc,TrangThai,TamTinh,PhiShip,GiamGia,TongThanhToan");

        foreach (var o in orders)
        {
            var statusLabel = DisplayFormatHelper.OrderStatusInfo(o.Status).Label;
            var orderTypeLabel = DisplayFormatHelper.OrderTypeName(o.OrderType);
            sb.AppendLine($"\"{o.OrderCode}\",\"{o.CreatedAt:dd/MM/yyyy HH:mm}\",\"{o.CustomerName.Replace("\"", "\"\"")}\",\"{o.PhoneNumber}\",\"{orderTypeLabel}\",\"{statusLabel}\",{o.SubTotal:0},{o.ShippingFee:0},{o.DiscountAmount:0},{o.TotalAmount:0}");
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var content = Encoding.UTF8.GetBytes(sb.ToString());
        var bytes = preamble.Concat(content).ToArray();
        var fileName = $"BaoCaoDoanhThu_{report.FromDate:yyyyMMdd}_{report.ToDate:yyyyMMdd}.csv";

        return File(bytes, "text/csv; charset=utf-8", fileName);
    }

    private async Task<RevenueReportViewModel> BuildReportAsync(DateOnly? fromDate, DateOnly? toDate)
    {
        var today = VnTime.Today;
        var to = toDate ?? today;
        var from = fromDate ?? to.AddDays(-29);
        if (from > to) (from, to) = (to, from);

        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var orders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.CreatedAt >= start && o.CreatedAt < end)
            .ToListAsync();

        var validOrders = orders.Where(o => o.Status == OrderStatus.Completed && o.PaymentStatus == PaymentStatus.Paid).ToList();
        var totalRevenue = validOrders.Sum(o => o.TotalAmount);
        var totalDiscount = validOrders.Sum(o => o.DiscountAmount);

        var dailyLabels = new List<string>();
        var dailyRev = new List<decimal>();
        for (var d = from; d <= to; d = d.AddDays(1))
        {
            var dStart = d.ToDateTime(TimeOnly.MinValue);
            var dEnd = dStart.AddDays(1);
            dailyLabels.Add(d.ToString("dd/MM"));
            dailyRev.Add(validOrders.Where(o => o.CreatedAt >= dStart && o.CreatedAt < dEnd).Sum(o => o.TotalAmount));
        }

        var categoryRevenues = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.CreatedAt >= start && oi.Order.CreatedAt < end && oi.Order.Status == OrderStatus.Completed && oi.Order.PaymentStatus == PaymentStatus.Paid)
            .Select(oi => new
            {
                CatName = oi.Dish != null ? oi.Dish.Category.Name : "Khác",
                oi.Quantity,
                oi.LineTotal
            })
            .GroupBy(x => x.CatName)
            .Select(g => new CategoryRevenueRowVm
            {
                CategoryName = g.Key,
                ItemsSold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(x => x.Revenue)
            .ToListAsync();

        var topDishes = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.CreatedAt >= start && oi.Order.CreatedAt < end && oi.Order.Status == OrderStatus.Completed && oi.Order.PaymentStatus == PaymentStatus.Paid)
            .GroupBy(oi => oi.DishName)
            .Select(g => new TopDishStatVm
            {
                DishName = g.Key,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(x => x.Revenue)
            .Take(10)
            .ToListAsync();

        return new RevenueReportViewModel
        {
            FromDate = from,
            ToDate = to,
            TotalRevenue = totalRevenue,
            TotalOrders = orders.Count,
            CompletedOrders = orders.Count(o => o.Status == OrderStatus.Completed),
            CancelledOrders = orders.Count(o => o.Status == OrderStatus.Cancelled),
            AverageOrderValue = validOrders.Count > 0 ? Math.Round(totalRevenue / validOrders.Count, 0) : 0,
            TotalDiscountGiven = totalDiscount,
            DailyLabels = dailyLabels,
            DailyRevenue = dailyRev,
            CategoryRevenues = categoryRevenues,
            TopDishes = topDishes
        };
    }
}
