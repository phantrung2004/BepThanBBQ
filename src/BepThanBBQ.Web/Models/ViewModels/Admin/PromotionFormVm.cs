using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Enums;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class PromotionFormVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã khuyến mãi.")]
    [MaxLength(40)]
    [Display(Name = "Mã khuyến mãi (viết liền không dấu)")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tên chương trình.")]
    [MaxLength(150)]
    [Display(Name = "Tiêu đề ưu đãi")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [Display(Name = "Loại giảm giá")]
    public DiscountType DiscountType { get; set; } = DiscountType.Percentage;

    [Required(ErrorMessage = "Vui lòng nhập giá trị giảm.")]
    [Range(1, 100000000, ErrorMessage = "Giá trị giảm phải lớn hơn 0.")]
    [Display(Name = "Giá trị giảm (% hoặc VNĐ)")]
    public decimal DiscountValue { get; set; } = 10;

    [Display(Name = "Giảm tối đa (VNĐ, tùy chọn)")]
    public decimal? MaxDiscountAmount { get; set; }

    [Range(0, 100000000)]
    [Display(Name = "Đơn hàng tối thiểu (VNĐ)")]
    public decimal MinOrderAmount { get; set; }

    [Required]
    [Display(Name = "Ngày bắt đầu")]
    public DateTime StartDate { get; set; } = VnTime.Now;

    [Required]
    [Display(Name = "Ngày kết thúc")]
    public DateTime EndDate { get; set; } = VnTime.Now.AddMonths(1);

    [Display(Name = "Giới hạn lượt dùng (bỏ trống = không giới hạn)")]
    public int? UsageLimit { get; set; }

    [Display(Name = "Hiển thị công khai trên trang Khuyến mãi")]
    public bool IsPublic { get; set; } = true;

    [Display(Name = "Đang kích hoạt")]
    public bool IsActive { get; set; } = true;
}
