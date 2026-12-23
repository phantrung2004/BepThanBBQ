using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Menu;

public class DishDetailViewModel
{
    public List<DishReview> Reviews { get; set; } = new();
    public int ReviewCount { get; set; }
    public double AverageRating { get; set; }
    public bool CanReview { get; set; }
    public DishReview? OwnReview { get; set; }
    public Dish Dish { get; set; } = null!;
    public List<string> GalleryImages { get; set; } = new();
    public List<Dish> RelatedDishes { get; set; } = new();
    public string Hotline { get; set; } = "1900 8686";
}
