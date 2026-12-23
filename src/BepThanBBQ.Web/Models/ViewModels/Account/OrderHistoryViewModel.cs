using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.ViewModels.Account;

public class OrderHistoryViewModel
{
    public OrderStatus? StatusFilter { get; set; }
    public List<Order> Orders { get; set; } = new();
}
