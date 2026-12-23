namespace BepThanBBQ.Web.Helpers;

/// <summary>
/// Tạo và duy trì SessionId ổn định cho giỏ hàng khách vãng lai.
/// </summary>
public static class CartSessionHelper
{
    private const string SessionKey = "BepThanBBQ.CartSessionId";

    public static string GetOrCreateCartSessionId(HttpContext httpContext)
    {
        var existing = httpContext.Session.GetString(SessionKey);
        if (!string.IsNullOrWhiteSpace(existing))
        {
            return existing;
        }

        var newId = Guid.NewGuid().ToString("N");
        httpContext.Session.SetString(SessionKey, newId);
        return newId;
    }

    public static string? TryGetCartSessionId(HttpContext httpContext)
    {
        return httpContext.Session.GetString(SessionKey);
    }
}
