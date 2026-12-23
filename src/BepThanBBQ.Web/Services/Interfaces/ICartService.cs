using BepThanBBQ.Web.Models.Entities;

namespace BepThanBBQ.Web.Services.Interfaces;

/// <summary>
/// Quản lý giỏ hàng theo tài khoản đăng nhập hoặc Session khách vãng lai.
/// </summary>
public interface ICartService
{
    Task<List<CartItem>> GetItemsAsync(string? userId, string sessionId);
    Task<int> GetTotalQuantityAsync(string? userId, string sessionId);
    Task AddOrIncrementAsync(string? userId, string sessionId, int dishId, int quantity = 1, string? note = null);
    Task UpdateQuantityAsync(string? userId, string sessionId, int cartItemId, int quantity);
    Task RemoveItemAsync(string? userId, string sessionId, int cartItemId);
    Task ClearAsync(string? userId, string sessionId);
    Task MergeGuestCartAsync(string sessionId, string userId);
}
