using Microsoft.AspNetCore.Mvc;
using ShopSmart.Models;
using ShopSmart.Services;

namespace ShopSmart.Controllers;

public class ShopController : Controller
{
    private readonly MarketplaceService _store;

    public ShopController(MarketplaceService store)
    {
        _store = store;
    }

    public IActionResult Index()
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        ViewBag.Sellers = _store.Sellers.Where(s => s.ProductCount > 0).ToList();
        return View(_store.Products);
    }



    public IActionResult Catalog(
        string category = "all",
        string[]? seller = null,
        string q = "",
        string sort = "featured",
        decimal? minPrice = null,
        decimal? maxPrice = null,
        bool promotionalOnly = false,
        double? minRating = null,
        int page = 1)
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        ViewBag.CategoryCounts = _store.Products
            .GroupBy(p => p.Category)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);
        ViewBag.SellerCounts = _store.Products
            .GroupBy(p => p.Seller)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        IEnumerable<Product> query = _store.Products.Where(p => p.Status == "Published");
        var selectedSellers = (seller ?? Array.Empty<string>())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (!string.Equals(category, "all", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        if (selectedSellers.Count > 0)
            query = query.Where(p => selectedSellers.Contains(p.Seller, StringComparer.OrdinalIgnoreCase));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (promotionalOnly)
            query = query.Where(p => p.DiscountPercent > 0 || p.OriginalPrice > p.Price);

        if (minRating.HasValue)
            query = query.Where(p => p.Rating >= minRating.Value);

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p =>
                p.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Seller.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Brand.Contains(q, StringComparison.OrdinalIgnoreCase));

        query = sort switch
        {
            "price-asc" => query.OrderBy(p => p.Price),
            "price-desc" => query.OrderByDescending(p => p.Price),
            "rating-desc" => query.OrderByDescending(p => p.Rating),
            "title-asc" => query.OrderBy(p => p.Title),
            "featured" => query.OrderByDescending(p => p.Featured).ThenByDescending(p => p.Rating),
            _ => query
        };

        var totalMatching = query.Count();
        const int pageSize = 24;
        var currentPage = Math.Max(1, page);
        var vm = new CatalogViewModel
        {
            Products = query.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList(),
            Sellers = _store.Sellers.Where(s => s.ProductCount > 0).ToList(),
            TotalProducts = _store.Products.Count,
            TotalMatching = totalMatching,
            Page = currentPage,
            PageSize = pageSize,
            SelectedCategory = category,
            SelectedSellers = selectedSellers,
            SearchQuery = q,
            SortBy = sort,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            PromotionalOnly = promotionalOnly,
            MinimumRating = minRating
        };
        return View(vm);
    }

    public IActionResult Product(string? id = null)
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        var product = _store.Products.FirstOrDefault(p => p.Id == id) ?? _store.Products.First();
        ViewBag.Related = _store.Products
            .Where(p => p.Id != product.Id && p.Category == product.Category)
            .Take(3)
            .ToList();
        return View(product);
    }

    public IActionResult Cart()
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        return View(_store.Cart);
    }

    [HttpPost]
    public IActionResult AddToCart(string productId, int quantity = 1, string returnUrl = "/Shop/Index")
    {
        _store.AddToCart(productId, quantity);
        return LocalRedirect(returnUrl);
    }

    [HttpPost]
    public IActionResult UpdateCartQty(string productId, int delta)
    {
        _store.UpdateCartQty(productId, delta);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    public IActionResult RemoveFromCart(string productId)
    {
        _store.RemoveFromCart(productId);
        return RedirectToAction(nameof(Cart));
    }

    public IActionResult Checkout()
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        return View(_store.Cart);
    }

    [HttpPost]
    public IActionResult PlaceOrder(string firstName, string lastName, string city, string paymentMethod)
    {
        var order = _store.PlaceOrder($"{firstName} {lastName}".Trim(), city, paymentMethod);
        TempData["ConfirmedOrderId"] = order.Id;
        return RedirectToAction(nameof(Account));
    }

    public IActionResult Account()
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        return View(_store.Orders);
    }
}
