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
        ViewBag.Sellers = _store.Sellers;
        return View(_store.Products);
    }

    public IActionResult Catalog(string category = "all", string seller = "", string q = "", string sort = "featured")
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        IEnumerable<Product> query = _store.Products.Where(p => p.Status == "Published");

        if (!string.Equals(category, "all", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(seller))
            query = query.Where(p => p.Seller.Equals(seller, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(p => p.Title.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Seller.Contains(q, StringComparison.OrdinalIgnoreCase));

        query = sort switch
        {
            "price-asc" => query.OrderBy(p => p.Price),
            "price-desc" => query.OrderByDescending(p => p.Price),
            "rating-desc" => query.OrderByDescending(p => p.Rating),
            _ => query
        };

        var vm = new CatalogViewModel
        {
            Products = query.ToList(),
            Sellers = _store.Sellers,
            SelectedCategory = category,
            SelectedSeller = seller,
            SearchQuery = q,
            SortBy = sort
        };
        return View(vm);
    }

    public IActionResult Product(string id = "studio-anc-headphones")
    {
        ViewBag.CartCount = _store.Cart.Sum(c => c.Quantity);
        var product = _store.Products.FirstOrDefault(p => p.Id == id) ?? _store.Products.First();
        ViewBag.Related = _store.Products.Where(p => p.Id != product.Id).Take(4).ToList();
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
