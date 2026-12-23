using System.ComponentModel.DataAnnotations;
namespace BepThanBBQ.Web.Models.Entities;
public class DishReview
{
    public int Id { get; set; }
    public int DishId { get; set; }
    public Dish Dish { get; set; } = null!;
    [MaxLength(450)] public string UserId { get; set; } = "";
    public ApplicationUser User { get; set; } = null!;
    [Range(1,5)] public int Rating { get; set; }
    [Required, MaxLength(1000)] public string Comment { get; set; } = "";
    public bool IsVisible { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}
