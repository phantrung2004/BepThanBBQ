using System.ComponentModel.DataAnnotations;
using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class DishListAdminVm
{
    public List<Dish> Dishes { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public int? CategoryId { get; set; }
    public string? Search { get; set; }
    public string? Availability { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalItems { get; set; }
}

public class DishFormVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
    [Display(Name = "Danh mục")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên món ăn.")]
    [MaxLength(150)]
    [Display(Name = "Tên món ăn")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    [Display(Name = "Mô tả ngắn")]
    public string? ShortDescription { get; set; }

    [MaxLength(4000)]
    [Display(Name = "Mô tả chi tiết")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
    [Range(1000, 100000000, ErrorMessage = "Giá bán từ 1.000đ trở lên.")]
    [Display(Name = "Giá bán (VNĐ)")]
    public decimal Price { get; set; }

    [Range(1000, 100000000, ErrorMessage = "Giá gốc từ 1.000đ trở lên.")]
    [Display(Name = "Giá gốc gạch ngang (nếu có)")]
    public decimal? OriginalPrice { get; set; }

    [MaxLength(300)]
    [Display(Name = "Đường dẫn ảnh hiện tại")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Tải ảnh mới (.jpg, .png, .webp <= 5MB)")]
    public IFormFile? ImageFile { get; set; }

    [MaxLength(100)]
    [Display(Name = "Khẩu phần")]
    public string? ServingSize { get; set; }

    [Range(0, 3)]
    [Display(Name = "Độ cay (0-3)")]
    public int SpiceLevel { get; set; }

    [Display(Name = "Món nổi bật")]
    public bool IsFeatured { get; set; }

    [Display(Name = "Bán chạy")]
    public bool IsBestSeller { get; set; }

    [Display(Name = "Món mới")]
    public bool IsNew { get; set; }

    [Display(Name = "Còn hàng / Đang phục vụ")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Hiển thị trên thực đơn")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; } = 1;

    public List<Category> Categories { get; set; } = new();
}
