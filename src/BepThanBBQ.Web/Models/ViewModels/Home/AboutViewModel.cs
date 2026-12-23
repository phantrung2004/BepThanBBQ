namespace BepThanBBQ.Web.Models.ViewModels.Home;

public class AboutViewModel
{
    public string RestaurantName { get; set; } = "BẾP THAN BBQ";
    public string Slogan { get; set; } = "Nướng ngon – Tròn vị Việt";
    public string Address { get; set; } = string.Empty;
    public string Hotline { get; set; } = "1900 8686";
    public string OpeningHours { get; set; } = string.Empty;
    public int DishCount { get; set; }
    public int CategoryCount { get; set; }
    public int TableCount { get; set; }
}
