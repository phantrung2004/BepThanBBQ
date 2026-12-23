namespace BepThanBBQ.Web.Models.ViewModels.Reservation;

public class ReservationLookupViewModel
{
    public string? Code { get; set; }
    public string? PhoneNumber { get; set; }
    public bool HasSearched { get; set; }
    public Entities.Reservation? Result { get; set; }
}
