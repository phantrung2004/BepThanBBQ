namespace BepThanBBQ.Web.Helpers;

/// <summary>
/// Cung cấp thời gian chuẩn theo múi giờ Việt Nam (UTC+7).
/// </summary>
public static class VnTime
{
    private static readonly TimeZoneInfo VnTimeZone = ResolveTimeZone();

    private static TimeZoneInfo ResolveTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
            }
            catch (TimeZoneNotFoundException)
            {
                return TimeZoneInfo.CreateCustomTimeZone("VN_UTC+7", TimeSpan.FromHours(7), "Vietnam Time", "Vietnam Time");
            }
        }
    }

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, VnTimeZone);

    public static DateOnly Today => DateOnly.FromDateTime(Now);
}
