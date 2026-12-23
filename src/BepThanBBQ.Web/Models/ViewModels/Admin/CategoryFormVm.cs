using System.ComponentModel.DataAnnotations;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class CategoryFormVm
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
    [MaxLength(100)]
    [Display(Name = "Tên danh mục")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }

    [Display(Name = "Thứ tự hiển thị")]
    public int DisplayOrder { get; set; } = 1;

    [Display(Name = "Kích hoạt hiển thị")]
    public bool IsActive { get; set; } = true;
}
