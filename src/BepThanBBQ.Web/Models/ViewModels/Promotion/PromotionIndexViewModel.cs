namespace BepThanBBQ.Web.Models.ViewModels.Promotion;

public class PromotionIndexViewModel
{
    public string RestaurantName { get; set; } = "BẾP THAN BBQ";
    public string Hotline { get; set; } = "1900 8686";
    public List<Entities.Promotion> ActivePromotions { get; set; } = new();
}
