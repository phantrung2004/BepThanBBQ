using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Menu;

public class MenuIndexViewModel
{
    public List<Category> Categories { get; set; } = new();
    public List<Dish> Dishes { get; set; } = new();

    public string? ActiveCategorySlug { get; set; }
    public string? ActiveCategoryName { get; set; }
    public string? Search { get; set; }
    public string? Tag { get; set; }
    public string? PriceRange { get; set; }
    public string? Sort { get; set; }

    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalItems { get; set; }
}
