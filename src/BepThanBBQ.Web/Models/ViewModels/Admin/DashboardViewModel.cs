using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class TopDishStatVm
{
    public string DishName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class DashboardViewModel
{
    public decimal TodayRevenue { get; set; }
    public decimal MonthRevenue { get; set; }
    public int PendingOrders { get; set; }
    public int TodayOrders { get; set; }
    public int TodayReservations { get; set; }
    public int PendingReservations { get; set; }
    public int TotalCustomers { get; set; }
    public int ActiveDishes { get; set; }
    public int UnreadMessages { get; set; }

    public List<string> Chart7DaysLabels { get; set; } = new();
    public List<decimal> Chart7DaysRevenue { get; set; } = new();

    public List<string> OrderStatusLabels { get; set; } = new();
    public List<int> OrderStatusCounts { get; set; } = new();

    public List<TopDishStatVm> TopDishes { get; set; } = new();
    public List<Order> RecentOrders { get; set; } = new();
    public List<Entities.Reservation> UpcomingReservations { get; set; } = new();
}
