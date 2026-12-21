using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ShopSmart.Models;

namespace ShopSmart.Data;

/// <summary>
/// Seeds the fixed roles, demo accounts, vendor stores, product catalogue
/// (from Data/catalog.json) and sample orders. Runs after migrations and is idempotent.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher<AppUser>>();

        // 1. Roles with fixed IDs: 1 Admin, 2 Vendor, 3 Customer.
        if (!await db.Roles.AnyAsync())
        {
            db.Roles.AddRange(
                new Role { Id = AppRoles.AdminId, Name = AppRoles.Admin },
                new Role { Id = AppRoles.VendorId, Name = AppRoles.Vendor },
                new Role { Id = AppRoles.CustomerId, Name = AppRoles.Customer });
            await db.SaveChangesAsync();
        }

        // 2. Demo accounts.
        var admin = await EnsureUserAsync(db, hasher, "admin@shopsmart.ma", "Admin#2026", "ShopSmart Admin", "Casablanca", AppRoles.AdminId);
        var atlas = await EnsureUserAsync(db, hasher, "atlas@shopsmart.ma", "Vendor#2026", "Atlas Tech Store", "Casablanca", AppRoles.VendorId);
        var casa = await EnsureUserAsync(db, hasher, "casa@shopsmart.ma", "Vendor#2026", "Casa Home Appliances", "Casablanca", AppRoles.VendorId);
        var rabat = await EnsureUserAsync(db, hasher, "rabat@shopsmart.ma", "Vendor#2026", "Rabat Digital Hub", "Rabat", AppRoles.VendorId);
        var customer = await EnsureUserAsync(db, hasher, "youssef@example.com", "Customer#2026", "Youssef El Amrani", "Casablanca", AppRoles.CustomerId);
        _ = admin;

        // 3. Vendor stores: three approved demo stores (with owners) and three
        //    pending seller applications waiting for the admin to review.
        if (!await db.Sellers.AnyAsync())
        {
            db.Sellers.AddRange(
                new SellerStore { Name = "Atlas Tech Store", Code = "AT", City = "Casablanca", Specialty = "Consumer Electronics", Rating = 4.9, ReviewCount = 520, Status = "Approved", OwnerId = atlas.Id },
                new SellerStore { Name = "Casa Home Appliances", Code = "CH", City = "Casablanca", Specialty = "Kitchen & Living", Rating = 4.9, ReviewCount = 384, Status = "Approved", OwnerId = casa.Id },
                new SellerStore { Name = "Rabat Digital Hub", Code = "RD", City = "Rabat", Specialty = "Computing & Mobile", Rating = 4.8, ReviewCount = 302, Status = "Approved", OwnerId = rabat.Id },
                new SellerStore { Name = "Tangier Audio Pro", Code = "TA", City = "Tangier", Specialty = "Audio & Headphones", Rating = 0, ReviewCount = 0, Status = "Pending" },
                new SellerStore { Name = "Casablanca Cable Co.", Code = "CC", City = "Casablanca", Specialty = "Cables & Connectivity", Rating = 0, ReviewCount = 0, Status = "Pending" },
                new SellerStore { Name = "Rabat Smart Devices", Code = "RS", City = "Rabat", Specialty = "Office Electronics", Rating = 0, ReviewCount = 0, Status = "Pending" }
            );
            await db.SaveChangesAsync();
        }

        // 4. Product catalogue (imported once from the bundled catalog.json).
        if (!await db.Products.AnyAsync())
        {
            var catalogPath = Path.Combine(AppContext.BaseDirectory, "Data", "catalog.json");
            if (File.Exists(catalogPath))
            {
                var imported = JsonSerializer.Deserialize<List<CatalogItem>>(
                    File.ReadAllText(catalogPath),
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (imported is { Count: > 0 })
                {
                    // Ids are auto-increment integers, so the text ids in catalog.json are ignored.
                    db.Products.AddRange(imported.Take(300).Select(item => new Product
                    {
                        Sku = item.Sku,
                        Title = item.Title,
                        Category = item.Category,
                        Seller = item.Seller,
                        Brand = item.Brand,
                        City = item.City,
                        ImageUrls = item.ImageUrls ?? new List<string>(),
                        Price = item.Price,
                        OriginalPrice = item.OriginalPrice,
                        DiscountPercent = item.DiscountPercent,
                        Rating = item.Rating,
                        ReviewCount = item.ReviewCount,
                        Stock = item.Stock,
                        ImageUrl = item.ImageUrl,
                        Featured = item.Featured,
                        BestSeller = item.BestSeller,
                        IsDemo = item.IsDemo,
                        Status = item.Status,
                        Description = item.Description
                    }));
                    await db.SaveChangesAsync();
                }
            }
        }

        // 5. Sample orders owned by the demo customer, with per-vendor order lines.
        if (!await db.Orders.AnyAsync())
        {
            var atlasProduct = await db.Products.Where(p => p.Seller == "Atlas Tech Store").OrderBy(p => p.Id).FirstOrDefaultAsync();
            var rabatProduct = await db.Products.Where(p => p.Seller == "Rabat Digital Hub").OrderBy(p => p.Id).FirstOrDefaultAsync();
            var casaProduct = await db.Products.Where(p => p.Seller == "Casa Home Appliances").OrderBy(p => p.Id).FirstOrDefaultAsync();

            db.Orders.AddRange(
                new OrderRecord
                {
                    Date = "11 Dec 2026", CustomerId = customer.Id, CustomerName = "Youssef El Amrani",
                    City = "Casablanca", Seller = "Atlas Tech Store", Status = "In Transit", PaymentMethod = "CMI", Total = 2030m,
                    Lines = new List<OrderLine>
                    {
                        new() { ProductId = atlasProduct?.Id ?? 0, ProductTitle = atlasProduct?.Title ?? "Atlas Tech Store order", Seller = "Atlas Tech Store", UnitPrice = 1995m, Quantity = 1, LineTotal = 1995m }
                    }
                },
                new OrderRecord
                {
                    Date = "24 Nov 2026", CustomerId = customer.Id, CustomerName = "Youssef El Amrani",
                    City = "Rabat", Seller = "Rabat Digital Hub", Status = "Delivered", PaymentMethod = "CMI", Total = 620m,
                    Lines = new List<OrderLine>
                    {
                        new() { ProductId = rabatProduct?.Id ?? 0, ProductTitle = rabatProduct?.Title ?? "Rabat Digital Hub order", Seller = "Rabat Digital Hub", UnitPrice = 585m, Quantity = 1, LineTotal = 585m }
                    }
                },
                new OrderRecord
                {
                    Date = "03 Oct 2026", CustomerId = customer.Id, CustomerName = "Youssef El Amrani",
                    City = "Casablanca", Seller = "Casa Home Appliances", Status = "Delivered", PaymentMethod = "COD", Total = 1150m,
                    Lines = new List<OrderLine>
                    {
                        new() { ProductId = casaProduct?.Id ?? 0, ProductTitle = casaProduct?.Title ?? "Casa Home Appliances order", Seller = "Casa Home Appliances", UnitPrice = 1115m, Quantity = 1, LineTotal = 1115m }
                    }
                }
            );
            await db.SaveChangesAsync();
        }
    }

    private static async Task<AppUser> EnsureUserAsync(
        AppDbContext db,
        IPasswordHasher<AppUser> hasher,
        string email,
        string password,
        string displayName,
        string city,
        int roleId)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is not null)
            return user;

        user = new AppUser
        {
            Email = email,
            DisplayName = displayName,
            City = city,
            RoleId = roleId
        };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    private sealed class CatalogItem
    {
        public string Sku { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Seller { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public List<string>? ImageUrls { get; set; }
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public int? DiscountPercent { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool Featured { get; set; }
        public bool BestSeller { get; set; }
        public bool IsDemo { get; set; }
        public string Status { get; set; } = "Published";
        public string Description { get; set; } = string.Empty;
    }
}
