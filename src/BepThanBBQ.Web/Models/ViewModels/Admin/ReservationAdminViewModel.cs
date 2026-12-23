using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class ReservationListAdminVm
{
    public List<Entities.Reservation> Reservations { get; set; } = new();
    public DateOnly? Date { get; set; }
    public ReservationStatus? Status { get; set; }
    public TableZone? Zone { get; set; }
    public string? Search { get; set; }
}

public class ReservationUpdateVm
{
    public int Id { get; set; }
    public int? DiningTableId { get; set; }
    public ReservationStatus Status { get; set; }
    public string? AdminNote { get; set; }
}
