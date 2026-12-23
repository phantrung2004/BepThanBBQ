namespace BepThanBBQ.Web.Services.Interfaces;

/// <summary>
/// Quản lý đọc và cập nhật cấu hình hệ thống (có bộ nhớ đệm).
/// </summary>
public interface ISettingService
{
    Task<string> GetValueAsync(string key, string defaultValue = "");
    Task<decimal> GetDecimalAsync(string key, decimal defaultValue = 0);
    Task<Dictionary<string, string>> GetAllAsync();
    Task UpdateAsync(string key, string value);
    void InvalidateCache();
}
