using System.ComponentModel.DataAnnotations.Schema;

namespace ShopSmart.Models;

public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Seller { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public List<string> ImageUrls { get; set; } = new();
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

/// <summary>
/// A marketplace store. It doubles as a seller application: an application starts
/// with Status "Pending", and an administrator moves it to "Approved" or "Rejected".
/// </summary>
public class SellerStore
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string Status { get; set; } = "Approved";
    public int? OwnerId { get; set; }
    public AppUser? Owner { get; set; }

    [NotMapped]
    public int ProductCount { get; set; }
}

public class CartItem
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; } = 1;
}

public class OrderRecord
{
    public int Id { get; set; }
    public string Date { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Seller { get; set; } = string.Empty;
    public string Status { get; set; } = "In Transit";
    public string PaymentMethod { get; set; } = "CMI";
    public decimal Total { get; set; }
    public List<OrderLine> Lines { get; set; } = new();
}

/// <summary>
/// One product line of an order. Seller is copied onto the line so each vendor
/// only sees the orders (and amounts) that belong to their own store.
/// </summary>
public class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public string Seller { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public OrderRecord? Order { get; set; }
}

public class AdminDashboardViewModel
{
    public int ProductCount { get; set; }
    public int OrderCount { get; set; }
    public int PendingRequestCount { get; set; }
    public int RegisteredSellerCount { get; set; }
    public int UserCount { get; set; }
    public List<SellerStore> Requests { get; set; } = new();
    public List<SellerStore> Vendors { get; set; } = new();
    public List<AppUser> Users { get; set; } = new();
}

public class VendorOrderRow
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal VendorTotal { get; set; }
}

public class SellerDashboardViewModel
{
    public SellerStore Store { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public List<VendorOrderRow> RecentOrders { get; set; } = new();
    public List<VendorOrderRow> Orders { get; set; } = new();
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
    public int LowStockCount { get; set; }
}

public class CatalogViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<SellerStore> Sellers { get; set; } = new();
    public int TotalProducts { get; set; }
    public string SelectedCategory { get; set; } = "all";
    public List<string> SelectedSellers { get; set; } = new();
    public string SearchQuery { get; set; } = string.Empty;
    public string SortBy { get; set; } = "featured";
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool PromotionalOnly { get; set; }
    public double? MinimumRating { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 24;
    public int TotalMatching { get; set; }
}
