using System.ComponentModel.DataAnnotations;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class StaffRowVm
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? StaffTitle { get; set; }
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class StaffCreateVm
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [MaxLength(120)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [Display(Name = "Email đăng nhập")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone]
    [MaxLength(20)]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Chức danh (VD: Thu ngân, Quản lý ca)")]
    public string? StaffTitle { get; set; }

    [Required]
    [Display(Name = "Vai trò hệ thống")]
    public string Role { get; set; } = Constants.AppRoles.Staff;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự, gồm chữ hoa, chữ thường và số.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mật khẩu")]
    public string Password { get; set; } = string.Empty;
}

public class StaffEditVm
{
    public string Id { get; set; } = string.Empty;

    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [MaxLength(120)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Phone]
    [MaxLength(20)]
    [Display(Name = "Số điện thoại")]
    public string PhoneNumber { get; set; } = string.Empty;

    [MaxLength(100)]
    [Display(Name = "Chức danh")]
    public string? StaffTitle { get; set; }

    [Required]
    [Display(Name = "Vai trò")]
    public string Role { get; set; } = Constants.AppRoles.Staff;

    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu mới tối thiểu 6 ký tự.")]
    [DataType(DataType.Password)]
    [Display(Name = "Đặt lại mật khẩu mới (bỏ trống nếu giữ nguyên)")]
    public string? NewPassword { get; set; }
}
