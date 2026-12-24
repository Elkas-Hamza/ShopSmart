using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopSmart.Data;
using ShopSmart.Models;
using ShopSmart.Services;

namespace ShopSmart.Controllers;

public class ShopController : Controller
{
    private readonly AppDbContext _db;
    private readonly CartService _cart;

    public ShopController(AppDbContext db, CartService cart)
    {
        _db = db;
        _cart = cart;
    }

    private int? CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }

    private IActionResult? RedirectVendorToSellerPortal()
        => User.IsInRole(AppRoles.Vendor) ? RedirectToAction("Seller", "Portals") : null;

    public async Task<IActionResult> Index()
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        var products = await _db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
        ViewBag.Sellers = await GetSellersWithCountsAsync(onlyWithProducts: true);
        return View(products);
    }

    public async Task<IActionResult> Catalog(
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
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        var published = _db.Products.AsNoTracking().Where(p => p.Status == "Published");

        var categoryGroups = await published
            .GroupBy(p => p.Category)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.CategoryCounts = categoryGroups.ToDictionary(x => x.Key, x => x.Count, StringComparer.OrdinalIgnoreCase);

        var sellerGroups = await published
            .GroupBy(p => p.Seller)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync();
        ViewBag.SellerCounts = sellerGroups.ToDictionary(x => x.Key, x => x.Count, StringComparer.OrdinalIgnoreCase);

        var query = published;
        var selectedSellers = (seller ?? Array.Empty<string>())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (!string.Equals(category, "all", StringComparison.OrdinalIgnoreCase))
            query = query.Where(p => p.Category == category);

        if (selectedSellers.Count > 0)
            query = query.Where(p => selectedSellers.Contains(p.Seller));

        if (minPrice.HasValue)
            query = query.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(p => p.Price <= maxPrice.Value);

        if (promotionalOnly)
            query = query.Where(p => p.DiscountPercent > 0 || p.OriginalPrice > p.Price);

        if (minRating.HasValue)
            query = query.Where(p => p.Rating >= minRating.Value);

        var term = q?.Trim();
        if (!string.IsNullOrWhiteSpace(term))
            query = query.Where(p => p.Title.Contains(term) || p.Seller.Contains(term) || p.Brand.Contains(term));

        query = sort switch
        {
            "price-asc" => query.OrderBy(p => p.Price),
            "price-desc" => query.OrderByDescending(p => p.Price),
            "rating-desc" => query.OrderByDescending(p => p.Rating),
            "title-asc" => query.OrderBy(p => p.Title),
            _ => query.OrderByDescending(p => p.Featured).ThenByDescending(p => p.Rating)
        };

        var totalMatching = await query.CountAsync();
        const int pageSize = 24;
        var currentPage = Math.Max(1, page);
        var products = await query.Skip((currentPage - 1) * pageSize).Take(pageSize).ToListAsync();

        var vm = new CatalogViewModel
        {
            Products = products,
            Sellers = await GetSellersWithCountsAsync(onlyWithProducts: true),
            TotalProducts = await _db.Products.CountAsync(),
            TotalMatching = totalMatching,
            Page = currentPage,
            PageSize = pageSize,
            SelectedCategory = category,
            SelectedSellers = selectedSellers,
            SearchQuery = q ?? string.Empty,
            SortBy = sort,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            PromotionalOnly = promotionalOnly,
            MinimumRating = minRating
        };
        return View(vm);
    }

    public async Task<IActionResult> Product(int? id = null)
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        var product = id.HasValue
            ? await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id.Value)
            : null;
        if (product is null)
        {
            product = await _db.Products.AsNoTracking().OrderBy(p => p.Id).FirstOrDefaultAsync();
            if (product is null)
                return NotFound();
        }

        ViewBag.Related = await _db.Products.AsNoTracking()
            .Where(p => p.Id != product.Id && p.Category == product.Category)
            .OrderBy(p => p.Id)
            .Take(3)
            .ToListAsync();
        return View(product);
    }

    public IActionResult Cart()
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        return View(_cart.GetCart());
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1, string returnUrl = "/Shop/Index")
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        var addedTitle = await _db.Products.AsNoTracking()
            .Where(p => p.Id == productId && p.Stock > 0)
            .Select(p => p.Title)
            .FirstOrDefaultAsync();
        if (addedTitle is not null)
        {
            _cart.Add(productId, quantity);
            TempData["CartAdded"] = addedTitle;
        }

        if (!Url.IsLocalUrl(returnUrl))
            returnUrl = "/Shop/Index";
        return LocalRedirect(returnUrl);
    }

    [HttpPost]
    public IActionResult UpdateCartQty(int productId, int delta)
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        _cart.UpdateQuantity(productId, delta);
        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    public IActionResult RemoveFromCart(int productId)
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        _cart.Remove(productId);
        return RedirectToAction(nameof(Cart));
    }

    [Authorize]
    public IActionResult Checkout()
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        return View(_cart.GetCart());
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> PlaceOrder(string firstName, string lastName, string city, string paymentMethod)
    {
        if (RedirectVendorToSellerPortal() is { } redirect)
            return redirect;

        var cart = _cart.GetCart();
        if (cart.Count == 0)
            return RedirectToAction(nameof(Cart));

        var subtotal = cart.Sum(i => i.Product.Price * i.Quantity);
        const decimal shipping = 35m;
        var userId = CurrentUserId() ?? 0;

        var order = new OrderRecord
        {
            Date = DateTime.UtcNow.ToString("dd MMM yyyy"),
            CustomerId = userId,
            CustomerName = $"{firstName} {lastName}".Trim(),
            City = string.IsNullOrWhiteSpace(city) ? "Casablanca" : city,
            Seller = string.Join(", ", cart.Select(c => c.Product.Seller).Distinct()),
            Status = "Confirmed",
            PaymentMethod = string.IsNullOrWhiteSpace(paymentMethod) ? "COD" : paymentMethod,
            Total = subtotal + shipping,
            Lines = cart.Select(item => new OrderLine
            {
                ProductId = item.Product.Id,
                ProductTitle = item.Product.Title,
                Seller = item.Product.Seller,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                LineTotal = item.Product.Price * item.Quantity
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        _cart.Clear();
        TempData["ConfirmedOrderId"] = order.Id;
        return RedirectToAction(nameof(Account));
    }

    [Authorize]
    public async Task<IActionResult> Account()
    {
        var userId = CurrentUserId() ?? 0;
        var orders = await _db.Orders.AsNoTracking()
            .Include(o => o.Lines)
            .Where(o => o.CustomerId == userId)
            .OrderByDescending(o => o.Id)
            .ToListAsync();

        var productIds = orders.SelectMany(o => o.Lines).Select(l => l.ProductId).Distinct().ToList();
        ViewBag.ProductImageUrls = await _db.Products.AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.ImageUrl);

        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        ViewBag.DisplayName = user?.DisplayName;
        ViewBag.Email = user?.Email;
        ViewBag.City = user?.City;

        return View(orders);
    }

    private async Task<List<SellerStore>> GetSellersWithCountsAsync(bool onlyWithProducts = false)
    {
        var sellers = await _db.Sellers.AsNoTracking()
            .Where(s => s.Status == "Approved")
            .OrderBy(s => s.Name)
            .ToListAsync();

        var counts = await _db.Products.AsNoTracking()
            .GroupBy(p => p.Seller)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync();
        var map = counts.ToDictionary(x => x.Key, x => x.Count, StringComparer.OrdinalIgnoreCase);

        foreach (var seller in sellers)
            seller.ProductCount = map.GetValueOrDefault(seller.Name);

        return onlyWithProducts ? sellers.Where(s => s.ProductCount > 0).ToList() : sellers;
    }
}
