using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Home;

public class CategorySummaryVm
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DishCount { get; set; }
}

public class HomeViewModel
{
    public string RestaurantName { get; set; } = "BẾP THAN BBQ";
    public string Slogan { get; set; } = "Nướng ngon – Tròn vị Việt";
    public string Hotline { get; set; } = "1900 8686";
    public string Address { get; set; } = string.Empty;
    public string OpeningHours { get; set; } = string.Empty;
    public int TotalDishes { get; set; }
    public int TotalTables { get; set; }

    public List<CategorySummaryVm> Categories { get; set; } = new();
    public List<Dish> FeaturedDishes { get; set; } = new();
    public List<Dish> BestSellerDishes { get; set; } = new();
    public List<Dish> ComboDishes { get; set; } = new();
    public List<Entities.Promotion> ActivePromotions { get; set; } = new();
}
