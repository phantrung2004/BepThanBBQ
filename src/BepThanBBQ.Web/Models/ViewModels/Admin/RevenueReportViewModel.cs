namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class CategoryRevenueRowVm
{
    public string CategoryName { get; set; } = string.Empty;
    public int ItemsSold { get; set; }
    public decimal Revenue { get; set; }
}

public class RevenueReportViewModel
{
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }

    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public decimal TotalDiscountGiven { get; set; }

    public List<string> DailyLabels { get; set; } = new();
    public List<decimal> DailyRevenue { get; set; } = new();

    public List<CategoryRevenueRowVm> CategoryRevenues { get; set; } = new();
    public List<TopDishStatVm> TopDishes { get; set; } = new();
}
