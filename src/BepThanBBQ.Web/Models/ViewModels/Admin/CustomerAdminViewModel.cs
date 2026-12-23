using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class CustomerRowVm
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalSpent { get; set; }
    public int ReservationCount { get; set; }
}

public class CustomerDetailVm
{
    public ApplicationUser Customer { get; set; } = null!;
    public List<Order> Orders { get; set; } = new();
    public List<Entities.Reservation> Reservations { get; set; } = new();
    public decimal TotalSpent { get; set; }
}
