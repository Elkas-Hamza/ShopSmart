using ShopSmart.Models;

namespace ShopSmart.Services;

public class MarketplaceService
{
    public List<Product> Products { get; } = new()
    {
        new Product
        {
            Id = "studio-anc-headphones",
            Sku = "AT-ANC-402",
            Title = "Studio ANC Wireless Headphones",
            Category = "Electronics",
            Seller = "Atlas Tech Store",
            City = "Casablanca",
            Price = 1290m,
            OriginalPrice = 1590m,
            DiscountPercent = 19,
            Rating = 4.8,
            ReviewCount = 124,
            Stock = 18,
            Featured = true,
            ImageUrl = "https://lh3.googleusercontent.com/aida/ALJJyrCZjqflS4GkszSmxmeuGKSF43owxgrX4ZMw4xRkcGJUW0ZdVtah6cZzkTkR3TUkgBjIGF__XsK044HNKClfbJR0-xP_6x86TLpBtgtrLA-FM130XFOyi7jgefYCChsr0nAokror6xqRZXFwms1PUZGzZ7w7yPLs66Iye78ZSbmv7uUXDw3q5vSCfBcJpJ7of0IlHryolKgeAbZHRjwqMFq8sorwL2HuWNCcTp04QwzWuJNvMNODU3jIcg",
            Description = "Hybrid Active Noise Cancellation (-42 dB) with 45-hour battery life and Bluetooth 5.3 multipoint."
        },
        new Product
        {
            Id = "barista-pro-espresso",
            Sku = "CH-ESP-090",
            Title = "Barista Pro 15-Bar Espresso Machine",
            Category = "Home & Kitchen",
            Seller = "Casa Home Appliances",
            City = "Casablanca",
            Price = 2490m,
            Rating = 4.9,
            ReviewCount = 89,
            Stock = 9,
            Featured = true,
            ImageUrl = "https://lh3.googleusercontent.com/aida/ALJJyrDhdkE9A-Ba3bK2gw2b0TNiss4uCUo8sSiW8fw7_VTcZYTYRWqmuABuBay4xOFhOSEvNAvu5CD5dOObdl_Rtm95Fiw4ejytdpiRaddBxUjh_IRVxM6vHRbLateKXh5EgVJfHYT8758Wmhn90skkkrnaSBntL6YVqIbzd3avltwPYo39qM4Qf2ULS4QzclyyqggIiT8S9_WaWKf8NGubYtXNNnSRjQNj6sll4rZzAtfZvLvrfsFaig",
            Description = "Commercial-grade 15-bar Italian pump espresso maker with PID thermoblock heating."
        },
        new Product
        {
            Id = "horizon-smartwatch",
            Sku = "RD-WCH-044",
            Title = "Horizon GPS Smartwatch 44mm",
            Category = "Electronics",
            Seller = "Rabat Digital Hub",
            City = "Rabat",
            Price = 890m,
            OriginalPrice = 1050m,
            DiscountPercent = 15,
            Rating = 4.7,
            ReviewCount = 62,
            Stock = 24,
            Featured = true,
            ImageUrl = "https://lh3.googleusercontent.com/aida/ALJJyrA7Ix-OQ-G6NjSqMR6Och8mM8xoOWXDjY1rIrRfW1V9pzW-Z1C7yzmL1q0XyO8jRrfsy97wxBymD1dFwCnIxuaa8O8msoWXTjRt8UX8i54_uH0Cg__WasDy9vOz8YFTL_XzyMCZJEorfrFc0MIW9J-IRVm4fwpabEdG8_YpaCpUez8rhYMTX9jy-9S4chJXYQeUe5LsDgZhl8UHHzHb_cIGvUk9BEWaJcaPJewJn_m9XxYe_1q30L7s",
            Description = "44mm AMOLED GPS smartwatch with 5ATM water resistance and 10-day battery endurance."
        },
        new Product
        {
            Id = "fes-leather-messenger",
            Sku = "TD-LTH-308",
            Title = "Fes Full-Grain Leather Messenger",
            Category = "Leather & Bags",
            Seller = "Tannerie Dar Leather",
            City = "Fes",
            Price = 1150m,
            Rating = 4.9,
            ReviewCount = 41,
            Stock = 7,
            Featured = true,
            ImageUrl = "https://lh3.googleusercontent.com/aida/ALJJyrBILlu9wczFbucMUBQl7Qm64mMNawIhCCOva1ys1RNrRmRgJJ8rXNNl-J9sHzRDiOtWT_fhYWefsNaHRdT23-Ia56aieT0uIzEkc0wFZyA0Zf88eKRHuNz3XWR3Too2OA1zOXXuVGBgSMJbrd8y89PI6U7HNqha8NQ2JlRF0YW_uuBJdwPMzm0ObQTgYMlZ-9DchvaOA-MSFTAdSvFFwQI9cwIMV0w8SUojDJmJmEOHhWyKoqHtIpiQ1Q",
            Description = "Hand-stitched vegetable-tanned Moroccan calfskin messenger fitting up to 15.6-inch laptops."
        },
        new Product
        {
            Id = "keycraft-mechanical-keyboard",
            Sku = "AT-KEY-118",
            Title = "KeyCraft Mechanical Keyboard",
            Category = "Office & Tech",
            Seller = "Atlas Tech Store",
            City = "Casablanca",
            Price = 740m,
            Rating = 4.8,
            ReviewCount = 112,
            Stock = 12,
            BestSeller = true,
            ImageUrl = "https://lh3.googleusercontent.com/aida/ALJJyrC5bxNysw5QpKBMP8ShFRNU6vDZ-1QFwN9uNPwWqzw3sfrrRAhi5QjpDLqsvWYCsDLGjzyaX_MVJ9Yf99Huwc8Lajqt1dd7A9IHQyTUov-5dlLFV42zo6FnxL6t04TABdI9BLrPvaPMnyHE1kVmP5x-yt8-hNaNMHdq1mr1LcRrUqvBV9nCkRFcmv72iUkNZfXCUg_fVpPjRc-XQndirjl76k5c0NvZJuC_5XHy0MtNuEBVgIBiuQ",
            Description = "75% hot-swappable wireless mechanical keyboard with AZERTY/QWERTY options."
        },
        new Product
        {
            Id = "safi-ceramic-set",
            Sku = "AS-CER-012",
            Title = "Safi Glazed Ceramic Set (12-Pc)",
            Category = "Home & Kitchen",
            Seller = "Atelier Safi Ceramics",
            City = "Safi",
            Price = 620m,
            Rating = 4.9,
            ReviewCount = 148,
            Stock = 11,
            BestSeller = true,
            ImageUrl = "https://lh3.googleusercontent.com/aida/ALJJyrCNUhSQ-7xlB9Fev3h5O6WpXhTUea9TaFmeSGB--uUbpO5nh3M9ZkHtN2ofCsWTriPY9d0hbj-fBZyzDhOhBaIJDKeTcWPbj806zeNav-b9bcHPnVbe3c7BmCwo1o2WJEDzILR44pW9dqWQZQxFCi1sB5zFEG6L6WeRVuIc-RQrdPKExS6EI5Wr9Y3Fpq3T6aSdLt857cviLLLwvMa4bYg5IREqDJVbPhnXci-rdOJx3thJg7BZiSIC5gk",
            Description = "Kiln-fired Moroccan stoneware dinnerware set with lead-free emerald glaze."
        }
    };

    public List<SellerStore> Sellers { get; } = new()
    {
        new SellerStore { Id = "atlas-tech", Name = "Atlas Tech Store", Code = "AT", City = "Casablanca", Specialty = "Consumer Electronics", Rating = 4.9, ReviewCount = 520, ProductCount = 340 },
        new SellerStore { Id = "casa-home", Name = "Casa Home Appliances", Code = "CH", City = "Casablanca", Specialty = "Kitchen & Living", Rating = 4.9, ReviewCount = 384, ProductCount = 215 },
        new SellerStore { Id = "tannerie-dar", Name = "Tannerie Dar Leather", Code = "TD", City = "Fes", Specialty = "Handcrafted Leather Goods", Rating = 4.8, ReviewCount = 210, ProductCount = 94 },
        new SellerStore { Id = "atelier-safi", Name = "Atelier Safi Ceramics", Code = "AS", City = "Safi", Specialty = "Tableware & Decor", Rating = 4.9, ReviewCount = 176, ProductCount = 128 },
    };

    public List<CartItem> Cart { get; } = new();

    public List<OrderRecord> Orders { get; } = new()
    {
        new OrderRecord { Id = "SS-2026-8419", Date = "11 Dec 2026", CustomerName = "Youssef El Amrani", City = "Casablanca", Seller = "Atlas Tech Store", Status = "In Transit", PaymentMethod = "CMI", Total = 2030m },
        new OrderRecord { Id = "SS-2026-7902", Date = "24 Nov 2026", CustomerName = "Youssef El Amrani", City = "Casablanca", Seller = "Atelier Safi Ceramics", Status = "Delivered", PaymentMethod = "CMI", Total = 620m },
        new OrderRecord { Id = "SS-2026-7114", Date = "03 Oct 2026", CustomerName = "Youssef El Amrani", City = "Casablanca", Seller = "Tannerie Dar Leather", Status = "Delivered", PaymentMethod = "COD", Total = 1150m },
    };

    public List<PendingSellerRequest> PendingSellers { get; } = new()
    {
        new PendingSellerRequest { Id = "req-1", StoreName = "Marrakech Copper Craft", City = "Marrakech", IceNumber = "ICE-00294182", Status = "Pending" },
        new PendingSellerRequest { Id = "req-2", StoreName = "Tangier Audio Pro", City = "Tangier", IceNumber = "ICE-00318490", Status = "Pending" },
        new PendingSellerRequest { Id = "req-3", StoreName = "Agadir Argan Cooperative", City = "Agadir", IceNumber = "ICE-00198431", Status = "Pending" },
    };

    public MarketplaceService()
    {
        Cart.Add(new CartItem { Product = Products[0], Quantity = 1 });
        Cart.Add(new CartItem { Product = Products[4], Quantity = 1 });
        Cart.Add(new CartItem { Product = Products[1], Quantity = 1 });
    }

    public void AddToCart(string productId, int quantity = 1)
    {
        var prod = Products.FirstOrDefault(p => p.Id == productId);
        if (prod is null) return;
        var existing = Cart.FirstOrDefault(c => c.Product.Id == productId);
        if (existing is not null) existing.Quantity += quantity;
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
