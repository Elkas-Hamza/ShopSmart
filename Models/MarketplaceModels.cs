namespace ShopSmart.Models;

public class Product
{
    public string Id { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Seller { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? OriginalPrice { get; set; }
    public int? DiscountPercent { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public int Stock { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public bool Featured { get; set; }
    public bool BestSeller { get; set; }
    public string Status { get; set; } = "Published";
    public string Description { get; set; } = string.Empty;
}

public class SellerStore
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public int ProductCount { get; set; }
}

public class CartItem
{
    public Product Product { get; set; } = new();
    public int Quantity { get; set; } = 1;
}

public class OrderRecord
{
    public string Id { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Seller { get; set; } = string.Empty;
    public string Status { get; set; } = "In Transit";
    public string PaymentMethod { get; set; } = "CMI";
    public decimal Total { get; set; }
}

public class PendingSellerRequest
{
    public string Id { get; set; } = string.Empty;
    public string StoreName { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string IceNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
}

public class CatalogViewModel
{
    public List<Product> Products { get; set; } = new();
    public List<SellerStore> Sellers { get; set; } = new();
    public string SelectedCategory { get; set; } = "all";
    public string SelectedSeller { get; set; } = string.Empty;
    public string SearchQuery { get; set; } = string.Empty;
    public string SortBy { get; set; } = "featured";
}
