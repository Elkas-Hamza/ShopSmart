using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ShopSmart.Data;
using ShopSmart.Models;

namespace ShopSmart.Services;

/// <summary>
/// Per-browser shopping cart kept in the session (only product ids and quantities
/// are stored; prices always come from the database).
/// </summary>
public class CartService
{
    private const string SessionKey = "ShopSmart.Cart";
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly AppDbContext _db;

    public CartService(IHttpContextAccessor httpContextAccessor, AppDbContext db)
    {
        _httpContextAccessor = httpContextAccessor;
        _db = db;
    }

    private ISession Session => _httpContextAccessor.HttpContext!.Session;

    public int Count => LoadQuantities().Values.Sum();

    public List<CartItem> GetCart()
    {
        var quantities = LoadQuantities();
        if (quantities.Count == 0)
            return new List<CartItem>();

        var ids = quantities.Keys.ToList();
        var products = _db.Products.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionary(p => p.Id);

        var items = new List<CartItem>();
        foreach (var (productId, quantity) in quantities)
        {
            if (!products.TryGetValue(productId, out var product))
                continue;

            var max = Math.Max(1, product.Stock);
            items.Add(new CartItem { Product = product, Quantity = Math.Clamp(quantity, 1, max) });
        }

        return items;
    }

    public void Add(int productId, int quantity = 1)
    {
        var product = _db.Products.AsNoTracking().FirstOrDefault(p => p.Id == productId);
        if (product is null || product.Stock <= 0)
            return;

        var quantities = LoadQuantities();
        var max = Math.Max(1, product.Stock);
        quantity = Math.Clamp(quantity, 1, max);
        quantities[productId] = quantities.TryGetValue(productId, out var existing)
            ? Math.Min(max, existing + quantity)
            : quantity;
        SaveQuantities(quantities);
    }

    public void UpdateQuantity(int productId, int delta)
    {
        var quantities = LoadQuantities();
        if (!quantities.TryGetValue(productId, out var current))
            return;

        var stock = _db.Products.AsNoTracking()
            .Where(p => p.Id == productId)
            .Select(p => p.Stock)
            .FirstOrDefault();
        var max = Math.Max(1, stock);
        quantities[productId] = Math.Clamp(current + delta, 1, max);
        SaveQuantities(quantities);
    }

    public void Remove(int productId)
    {
        var quantities = LoadQuantities();
        if (quantities.Remove(productId))
            SaveQuantities(quantities);
    }

    public void Clear() => Session.Remove(SessionKey);

    private Dictionary<int, int> LoadQuantities()
    {
        var json = Session.GetString(SessionKey);
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<int, int>();

        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, int>>(json) ?? new Dictionary<int, int>();
        }
        catch (JsonException)
        {
            return new Dictionary<int, int>();
        }
    }

    private void SaveQuantities(Dictionary<int, int> quantities)
    {
        if (quantities.Count == 0)
        {
            Session.Remove(SessionKey);
            return;
        }

        Session.SetString(SessionKey, JsonSerializer.Serialize(quantities));
    }
}
