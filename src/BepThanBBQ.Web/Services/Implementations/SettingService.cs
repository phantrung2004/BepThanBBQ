using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace BepThanBBQ.Web.Services.Implementations;

public class SettingService : ISettingService
{
    private const string CacheKey = "BepThanBBQ.SystemSettings";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(15);

    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    public SettingService(ApplicationDbContext context, IMemoryCache cache)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<Dictionary<string, string>> GetAllAsync()
    {
        if (_cache.TryGetValue(CacheKey, out Dictionary<string, string>? cached) && cached is not null)
        {
            return cached;
        }

        var settings = await _context.SystemSettings
            .AsNoTracking()
            .ToDictionaryAsync(s => s.Key, s => s.Value);

        _cache.Set(CacheKey, settings, CacheDuration);
        return settings;
    }

    public async Task<string> GetValueAsync(string key, string defaultValue = "")
    {
        var all = await GetAllAsync();
        return all.TryGetValue(key, out var val) && !string.IsNullOrWhiteSpace(val) ? val : defaultValue;
    }

    public async Task<decimal> GetDecimalAsync(string key, decimal defaultValue = 0)
    {
        var raw = await GetValueAsync(key);
        return decimal.TryParse(raw, out var result) ? result : defaultValue;
    }

    public async Task UpdateAsync(string key, string value)
    {
        var setting = await _context.SystemSettings.FirstOrDefaultAsync(s => s.Key == key);
        if (setting is null)
        {
            return;
        }

        setting.Value = value;
        setting.UpdatedAt = VnTime.Now;
        await _context.SaveChangesAsync();
        InvalidateCache();
    }

    public void InvalidateCache() => _cache.Remove(CacheKey);
}
