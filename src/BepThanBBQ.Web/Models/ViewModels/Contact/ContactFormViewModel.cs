using System.ComponentModel.DataAnnotations;

namespace BepThanBBQ.Web.Models.ViewModels.Contact;

public class ContactFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [MaxLength(120, ErrorMessage = "Họ tên tối đa 120 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập địa chỉ email.")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
    [MaxLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề liên hệ.")]
    [MaxLength(200, ErrorMessage = "Tiêu đề tối đa 200 ký tự.")]
    [Display(Name = "Chủ đề")]
    public string Subject { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nội dung lời nhắn.")]
    [MaxLength(2000, ErrorMessage = "Nội dung tối đa 2000 ký tự.")]
    [Display(Name = "Nội dung")]
    public string Message { get; set; } = string.Empty;

    // Display restaurant info alongside form
    public string RestaurantName { get; set; } = "BẾP THAN BBQ";
    public string Address { get; set; } = string.Empty;
    public string Hotline { get; set; } = "1900 8686";
    public string RestaurantEmail { get; set; } = "lienhe@bepthanbbq.vn";
    public string OpeningHours { get; set; } = string.Empty;
    public string MapEmbedUrl { get; set; } = string.Empty;
}
