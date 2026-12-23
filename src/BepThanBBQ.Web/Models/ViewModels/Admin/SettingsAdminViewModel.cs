using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Models.ViewModels.Admin;

public class SettingsAdminViewModel
{
    public List<SystemSetting> Settings { get; set; } = new();
    public List<ContactMessage> ContactMessages { get; set; } = new();
}
