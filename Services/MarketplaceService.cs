using ShopSmart.Models;
using System.Text.Json;

namespace ShopSmart.Services;

public class MarketplaceService
{
    public List<Product> Products { get; } = new();

    public List<SellerStore> Sellers { get; } = new()
    {
        new SellerStore { Id = "atlas-tech", Name = "Atlas Tech Store", Code = "AT", City = "Casablanca", Specialty = "Consumer Electronics", Rating = 4.9, ReviewCount = 520, ProductCount = 340 },
        new SellerStore { Id = "casa-home", Name = "Casa Home Appliances", Code = "CH", City = "Casablanca", Specialty = "Kitchen & Living", Rating = 4.9, ReviewCount = 384, ProductCount = 215 },
        new SellerStore { Id = "rabat-digital", Name = "Rabat Digital Hub", Code = "RD", City = "Rabat", Specialty = "Computing & Mobile", Rating = 4.8, ReviewCount = 302, ProductCount = 0 },
    };

    public List<CartItem> Cart { get; } = new();

    public List<OrderRecord> Orders { get; } = new()
    {
        new OrderRecord { Id = "SS-2026-8419", Date = "11 Dec 2026", CustomerName = "Youssef El Amrani", City = "Casablanca", Seller = "Atlas Tech Store", Status = "In Transit", PaymentMethod = "CMI", Total = 2030m },
        new OrderRecord { Id = "SS-2026-7902", Date = "24 Nov 2026", CustomerName = "Youssef El Amrani", City = "Rabat", Seller = "Rabat Digital Hub", Status = "Delivered", PaymentMethod = "CMI", Total = 620m },
        new OrderRecord { Id = "SS-2026-7114", Date = "03 Oct 2026", CustomerName = "Youssef El Amrani", City = "Casablanca", Seller = "Casa Home Appliances", Status = "Delivered", PaymentMethod = "COD", Total = 1150m },
    };

    public List<PendingSellerRequest> PendingSellers { get; } = new()
    {
        new PendingSellerRequest { Id = "req-1", StoreName = "Tangier Audio Pro", City = "Tangier", IceNumber = "ICE-00294182", Status = "Pending" },
        new PendingSellerRequest { Id = "req-2", StoreName = "Casablanca Cable Co.", City = "Casablanca", IceNumber = "ICE-00318490", Status = "Pending" },
        new PendingSellerRequest { Id = "req-3", StoreName = "Rabat Smart Devices", City = "Rabat", IceNumber = "ICE-00198431", Status = "Pending" },
    };

    public MarketplaceService()
    {
        var catalogPath = Path.Combine(AppContext.BaseDirectory, "Data", "catalog.json");
        if (File.Exists(catalogPath))
        {
            var importedProducts = JsonSerializer.Deserialize<List<Product>>(
                File.ReadAllText(catalogPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (importedProducts is { Count: > 0 })
            {
                Products.Clear();
                Products.AddRange(importedProducts.Take(300));
            }
        }

        foreach (var seller in Sellers)
            seller.ProductCount = Products.Count(p => p.Seller == seller.Name);

        foreach (var product in Products.GroupBy(p => p.Seller).Select(group => group.First()).Take(3))
            Cart.Add(new CartItem { Product = product, Quantity = 1 });
    }

    public void AddToCart(string productId, int quantity = 1)
    {
        var prod = Products.FirstOrDefault(p => p.Id == productId);
        if (prod is null) return;
        quantity = Math.Clamp(quantity, 1, Math.Max(1, prod.Stock));
        var existing = Cart.FirstOrDefault(c => c.Product.Id == productId);
        if (existing is not null) existing.Quantity = Math.Min(prod.Stock, existing.Quantity + quantity);
        else Cart.Add(new CartItem { Product = prod, Quantity = quantity });
    }

    public void UpdateCartQty(string productId, int delta)
    {
        var existing = Cart.FirstOrDefault(c => c.Product.Id == productId);
        if (existing is null) return;
        existing.Quantity = Math.Max(1, existing.Quantity + delta);
    }

    public void RemoveFromCart(string productId) => Cart.RemoveAll(c => c.Product.Id == productId);

    public OrderRecord PlaceOrder(string customerName, string city, string paymentMethod)
    {
        var subtotal = Cart.Sum(i => i.Product.Price * i.Quantity);
        var total = subtotal + (Cart.Count > 0 ? 35m : 0m);
        var order = new OrderRecord
        {
            Id = $"SS-2026-{Random.Shared.Next(8500, 9999)}",
            Date = DateTime.UtcNow.ToString("dd MMM yyyy"),
            CustomerName = customerName,
            City = city,
            Seller = string.Join(", ", Cart.Select(c => c.Product.Seller).Distinct()),
            Status = "Confirmed",
            PaymentMethod = paymentMethod,
            Total = total,
        };
        Orders.Insert(0, order);
        Cart.Clear();
        return order;
    }
}
