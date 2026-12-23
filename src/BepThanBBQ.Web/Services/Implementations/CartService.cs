using BepThanBBQ.Web.Data;
using BepThanBBQ.Web.Helpers;
using BepThanBBQ.Web.Models.Entities;
using BepThanBBQ.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BepThanBBQ.Web.Services.Implementations;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;

    public CartService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<CartItem>> GetItemsAsync(string? userId, string sessionId)
    {
        var query = BuildOwnerQuery(userId, sessionId);
        return await query
            .Include(c => c.Dish)
            .ThenInclude(d => d.Category)
            .Where(c => c.Dish.IsActive)
            .OrderBy(c => c.CreatedAt)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<int> GetTotalQuantityAsync(string? userId, string sessionId)
    {
        return await BuildOwnerQuery(userId, sessionId)
            .Where(c => c.Dish.IsActive && c.Dish.IsAvailable)
            .SumAsync(c => (int?)c.Quantity) ?? 0;
    }

    public async Task AddOrIncrementAsync(string? userId, string sessionId, int dishId, int quantity = 1, string? note = null)
    {
        if (quantity < 1)
        {
            quantity = 1;
        }

        var dish = await _context.Dishes
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == dishId && d.IsActive && d.IsAvailable);

        if (dish is null)
        {
            throw new InvalidOperationException("Món ăn không tồn tại hoặc hiện đã tạm hết.");
        }

        var existing = await BuildOwnerQuery(userId, sessionId)
            .FirstOrDefaultAsync(c => c.DishId == dishId);

        var now = VnTime.Now;
        if (existing is not null)
        {
            existing.Quantity += quantity;
            if (!string.IsNullOrWhiteSpace(note))
            {
                existing.Note = note.Trim();
            }
            existing.UpdatedAt = now;
        }
        else
        {
            var item = new CartItem
            {
                UserId = userId,
                SessionId = userId is null ? sessionId : null,
                DishId = dishId,
                Quantity = quantity,
                Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
                CreatedAt = now
            };
            await _context.CartItems.AddAsync(item);
        }

        await _context.SaveChangesAsync();
    }

    public async Task UpdateQuantityAsync(string? userId, string sessionId, int cartItemId, int quantity)
    {
        var item = await BuildOwnerQuery(userId, sessionId)
            .FirstOrDefaultAsync(c => c.Id == cartItemId);

        if (item is null)
        {
            return;
        }

        if (quantity <= 0)
        {
            _context.CartItems.Remove(item);
        }
        else
        {
            item.Quantity = quantity;
            item.UpdatedAt = VnTime.Now;
        }

        await _context.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(string? userId, string sessionId, int cartItemId)
    {
        var item = await BuildOwnerQuery(userId, sessionId)
            .FirstOrDefaultAsync(c => c.Id == cartItemId);

        if (item is null)
        {
            return;
        }

        _context.CartItems.Remove(item);
        await _context.SaveChangesAsync();
    }

    public async Task ClearAsync(string? userId, string sessionId)
    {
        var items = await BuildOwnerQuery(userId, sessionId).ToListAsync();
        if (items.Count > 0)
        {
            _context.CartItems.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }

    public async Task MergeGuestCartAsync(string sessionId, string userId)
    {
        if (string.IsNullOrWhiteSpace(sessionId) || string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        var guestItems = await _context.CartItems
            .Where(c => c.SessionId == sessionId && c.UserId == null)
            .ToListAsync();

        if (guestItems.Count == 0)
        {
            return;
        }

        var userItems = await _context.CartItems
            .Where(c => c.UserId == userId)
            .ToListAsync();

        var now = VnTime.Now;
        foreach (var guestItem in guestItems)
        {
            var match = userItems.FirstOrDefault(u => u.DishId == guestItem.DishId);
            if (match is not null)
            {
                match.Quantity += guestItem.Quantity;
                match.UpdatedAt = now;
                _context.CartItems.Remove(guestItem);
            }
            else
            {
                guestItem.UserId = userId;
                guestItem.SessionId = null;
                guestItem.UpdatedAt = now;
            }
        }

        await _context.SaveChangesAsync();
    }

    private IQueryable<CartItem> BuildOwnerQuery(string? userId, string sessionId)
    {
        return !string.IsNullOrEmpty(userId)
            ? _context.CartItems.Where(c => c.UserId == userId)
            : _context.CartItems.Where(c => c.SessionId == sessionId && c.UserId == null);
    }
}
