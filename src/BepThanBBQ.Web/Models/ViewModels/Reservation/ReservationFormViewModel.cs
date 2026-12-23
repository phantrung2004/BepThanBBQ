using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.ViewModels.Reservation;

public class ReservationFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [MaxLength(120, ErrorMessage = "Họ tên tối đa 120 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string CustomerName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [MaxLength(150)]
    [Display(Name = "Email (tùy chọn)")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày đặt bàn.")]
    [Display(Name = "Ngày dùng bữa")]
    public DateOnly ReservationDate { get; set; } = VnTime.Today;

    [Required(ErrorMessage = "Vui lòng chọn khung giờ.")]
    [Display(Name = "Giờ đến")]
    public TimeOnly ReservationTime { get; set; } = new(18, 30);

    [Required(ErrorMessage = "Vui lòng chọn số lượng khách.")]
    [Range(1, 30, ErrorMessage = "Số lượng khách từ 1 đến 30 người.")]
    [Display(Name = "Số lượng khách")]
    public int GuestCount { get; set; } = 4;

    [Display(Name = "Khu vực mong muốn")]
    public TableZone PreferredZone { get; set; } = TableZone.Indoor;

    [MaxLength(500, ErrorMessage = "Ghi chú tối đa 500 ký tự.")]
    [Display(Name = "Ghi chú đặc biệt (sinh nhật, ghế trẻ em, dị ứng...)")]
    public string? SpecialRequests { get; set; }

    // Display context
    public string Hotline { get; set; } = "1900 8686";
    public string Address { get; set; } = string.Empty;
    public string OpeningHours { get; set; } = string.Empty;
    public int IndoorTableCount { get; set; }
    public int GardenTableCount { get; set; }
    public int VipTableCount { get; set; }
}
