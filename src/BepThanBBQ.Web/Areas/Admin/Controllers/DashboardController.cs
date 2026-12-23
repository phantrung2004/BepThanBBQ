using BepThanBBQ.Web.Constants;
using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;
using BepThanBBQ.Web.Models.ViewModels.Admin;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Microsoft.AspNetCore.Authorization.Authorize(AuthenticationSchemes = BepThanBBQ.Web.Constants.AppAuthentication.AdminCookie, Roles = "Admin,Staff")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;

    public DashboardController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var now = VnTime.Now;
        var today = VnTime.Today;
        var todayStart = today.ToDateTime(TimeOnly.MinValue);
        var monthStart = new DateTime(now.Year, now.Month, 1);
        var sevenDaysAgo = today.AddDays(-6).ToDateTime(TimeOnly.MinValue);

        var activeOrders = await _context.Orders
            .AsNoTracking()
            .Where(o => o.CreatedAt >= monthStart || o.CreatedAt >= sevenDaysAgo)
            .Select(o => new { o.CreatedAt, o.Status, o.PaymentStatus, o.TotalAmount })
            .ToListAsync();

        var nonCancelled = activeOrders.Where(o => o.Status == OrderStatus.Completed && o.PaymentStatus == PaymentStatus.Paid).ToList();

        var todayRevenue = nonCancelled.Where(o => o.CreatedAt >= todayStart).Sum(o => o.TotalAmount);
        var monthRevenue = nonCancelled.Where(o => o.CreatedAt >= monthStart).Sum(o => o.TotalAmount);

        var customerRoleId = await _context.Roles
            .Where(r => r.Name == AppRoles.Customer)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var totalCustomers = customerRoleId is not null
            ? await _context.UserRoles.CountAsync(ur => ur.RoleId == customerRoleId)
            : 0;

        // 7-day chart
        var labels = new List<string>();
        var values = new List<decimal>();
        for (var i = 6; i >= 0; i--)
        {
            var day = today.AddDays(-i);
            var dayStart = day.ToDateTime(TimeOnly.MinValue);
            var dayEnd = dayStart.AddDays(1);
            labels.Add(day.ToString("dd/MM"));
            values.Add(nonCancelled
                .Where(o => o.CreatedAt >= dayStart && o.CreatedAt < dayEnd)
                .Sum(o => o.TotalAmount));
        }

        // Order status distribution
        var statusGroups = await _context.Orders
            .AsNoTracking()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var topDishes = await _context.OrderItems
            .AsNoTracking()
            .Where(oi => oi.Order.Status == OrderStatus.Completed && oi.Order.PaymentStatus == PaymentStatus.Paid)
            .GroupBy(oi => oi.DishName)
            .Select(g => new TopDishStatVm
            {
                DishName = g.Key,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(x => x.QuantitySold)
            .Take(5)
            .ToListAsync();

        var recentOrders = await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .ToListAsync();

        var upcomingReservations = await _context.Reservations
            .AsNoTracking()
            .Include(r => r.DiningTable)
            .Where(r => r.ReservationDate >= today && r.Status != ReservationStatus.Cancelled && r.Status != ReservationStatus.NoShow)
            .OrderBy(r => r.ReservationDate)
            .ThenBy(r => r.ReservationTime)
            .Take(5)
            .ToListAsync();

        var model = new DashboardViewModel
        {
            TodayRevenue = todayRevenue,
            MonthRevenue = monthRevenue,
            PendingOrders = await _context.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
            TodayOrders = await _context.Orders.CountAsync(o => o.CreatedAt >= todayStart),
            TodayReservations = await _context.Reservations.CountAsync(r => r.ReservationDate == today && r.Status != ReservationStatus.Cancelled),
            PendingReservations = await _context.Reservations.CountAsync(r => r.Status == ReservationStatus.Pending),
            TotalCustomers = totalCustomers,
            ActiveDishes = await _context.Dishes.CountAsync(d => d.IsActive && d.IsAvailable),
            UnreadMessages = await _context.ContactMessages.CountAsync(m => !m.IsRead),
            Chart7DaysLabels = labels,
            Chart7DaysRevenue = values,
            OrderStatusLabels = statusGroups.Select(s => DisplayFormatHelper.OrderStatusInfo(s.Status).Label).ToList(),
            OrderStatusCounts = statusGroups.Select(s => s.Count).ToList(),
            TopDishes = topDishes,
            RecentOrders = recentOrders,
            UpcomingReservations = upcomingReservations
        };

        return View(model);
    }
}
