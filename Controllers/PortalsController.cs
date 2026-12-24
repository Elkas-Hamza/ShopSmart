using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopSmart.Data;
using ShopSmart.Models;

namespace ShopSmart.Controllers;

[Authorize]
public class PortalsController : Controller
{
    private readonly AppDbContext _db;

    public PortalsController(AppDbContext db)
    {
        _db = db;
    }

    private int? CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Admin()
    {
        var model = new AdminDashboardViewModel
        {
            ProductCount = await _db.Products.CountAsync(),
            OrderCount = await _db.Orders.CountAsync(),
            PendingRequestCount = await _db.Sellers.CountAsync(s => s.Status == "Pending"),
            RegisteredSellerCount = await _db.Sellers.CountAsync(s => s.Status == "Approved"),
            UserCount = await _db.Users.CountAsync(),
            Requests = await _db.Sellers.AsNoTracking()
                .Include(s => s.Owner)
                .Where(s => s.Status == "Pending")
                .OrderBy(s => s.Name)
                .ToListAsync(),
            Vendors = await _db.Sellers.AsNoTracking()
                .Include(s => s.Owner)
                .Where(s => s.Status == "Approved")
                .OrderBy(s => s.Name)
                .ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> DecideSeller(int id, string decision)
    {
        var request = await _db.Sellers
            .Include(s => s.Owner)
            .FirstOrDefaultAsync(s => s.Id == id && s.Status == "Pending");
        if (request is not null)
        {
            if (decision == "Approved")
            {
                request.Status = "Approved";
                if (request.Owner is not null)
                    request.Owner.RoleId = AppRoles.VendorId;
                TempData["AdminMessage"] = $"'{request.Name}' was approved and can now open the seller dashboard.";
            }
            else if (decision == "Rejected")
            {
                request.Status = "Rejected";
                TempData["AdminMessage"] = $"'{request.Name}' was rejected.";
            }

            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Admin));
    }

    [Authorize(Roles = AppRoles.Vendor)]
    public async Task<IActionResult> Seller()
    {
        var model = await GetSellerDashboardAsync();
        return model is null ? RedirectToAction("Apply", "Account") : View(model);
    }

    [Authorize(Roles = AppRoles.Vendor)]
    public async Task<IActionResult> SellerProducts()
    {
        var model = await GetSellerDashboardAsync();
        return model is null ? RedirectToAction("Apply", "Account") : View(model);
    }

    [Authorize(Roles = AppRoles.Vendor)]
    public async Task<IActionResult> NewProduct()
    {
        var model = await GetSellerDashboardAsync();
        return model is null ? RedirectToAction("Apply", "Account") : View(model);
    }

    [Authorize(Roles = AppRoles.Vendor)]
    public async Task<IActionResult> SellerOrders()
    {
        var model = await GetSellerDashboardAsync();
        return model is null ? RedirectToAction("Apply", "Account") : View(model);
    }

    private async Task<SellerDashboardViewModel?> GetSellerDashboardAsync()
    {
        var userId = CurrentUserId() ?? 0;
        var store = await _db.Sellers.AsNoTracking()
            .FirstOrDefaultAsync(s => s.OwnerId == userId && s.Status == "Approved");
        if (store is null)
            return null;

        var products = await _db.Products.AsNoTracking()
            .Where(p => p.Seller == store.Name)
            .OrderByDescending(p => p.Featured)
            .ThenBy(p => p.Title)
            .ToListAsync();
        store.ProductCount = products.Count;

        // Only orders that contain an order line belonging to this vendor's store.
        var lines = await _db.OrderLines.AsNoTracking()
            .Where(l => l.Seller == store.Name)
            .ToListAsync();
        var orderIds = lines.Select(l => l.OrderId).Distinct().ToList();
        var orders = await _db.Orders.AsNoTracking()
            .Where(o => orderIds.Contains(o.Id))
            .ToListAsync();

        var rows = orders
            .Select(o => new VendorOrderRow
            {
                OrderId = o.Id,
                CustomerName = o.CustomerName,
                Status = o.Status,
                VendorTotal = lines.Where(l => l.OrderId == o.Id).Sum(l => l.LineTotal)
            })
            .OrderByDescending(r => r.OrderId)
            .ToList();

        return new SellerDashboardViewModel
        {
            Store = store,
            Products = products,
            RecentOrders = rows.Take(5).ToList(),
            Orders = rows,
            OrderCount = rows.Count,
            Revenue = rows.Sum(r => r.VendorTotal),
            LowStockCount = products.Count(p => p.Stock <= 10)
        };
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Vendor)]
    public async Task<IActionResult> AddProduct(string title, string category, string? sku, decimal price, int stock, string? description, string? imageUrl)
    {
        var userId = CurrentUserId() ?? 0;
        var store = await _db.Sellers.FirstOrDefaultAsync(s => s.OwnerId == userId && s.Status == "Approved");
        if (store is null)
            return Forbid();

        if (string.IsNullOrWhiteSpace(title) || price <= 0 || stock < 0)
        {
            TempData["SellerError"] = "Please enter a product title, a price greater than zero and a non-negative stock.";
            return RedirectToAction(nameof(NewProduct));
        }

        var productSku = string.IsNullOrWhiteSpace(sku) ? await NextSkuAsync(store) : sku.Trim();
        var product = new Product
        {
            Title = title.Trim(),
            Category = string.IsNullOrWhiteSpace(category) ? "Computers & Accessories" : category.Trim(),
            Sku = productSku,
            Price = price,
            Stock = stock,
            Seller = store.Name,
            City = store.City,
            Rating = 5.0,
            ReviewCount = 1,
            ImageUrl = string.IsNullOrWhiteSpace(imageUrl) ? "/images/product-placeholder.svg" : imageUrl.Trim(),
            ImageUrls = new List<string>(),
            Description = description?.Trim() ?? string.Empty,
            Status = "Published",
            IsDemo = false
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        TempData["SellerMessage"] = $"'{product.Title}' was published in {store.Name}.";
        return RedirectToAction(nameof(SellerProducts));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Vendor)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var userId = CurrentUserId() ?? 0;
        var store = await _db.Sellers.AsNoTracking()
            .FirstOrDefaultAsync(s => s.OwnerId == userId && s.Status == "Approved");
        if (store is null)
            return Forbid();

        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id && p.Seller == store.Name);
        if (product is not null)
        {
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            TempData["SellerMessage"] = $"'{product.Title}' was removed.";
        }

        return RedirectToAction(nameof(SellerProducts));
    }

    [HttpPost]
    [Authorize(Roles = AppRoles.Vendor)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, string status)
    {
        var userId = CurrentUserId() ?? 0;
        var store = await _db.Sellers.AsNoTracking()
            .FirstOrDefaultAsync(s => s.OwnerId == userId && s.Status == "Approved");
        if (store is null)
            return Forbid();

        var allowedStatuses = new[] { "Confirmed", "Preparing", "In Transit", "Delivered" };
        var newStatus = allowedStatuses.FirstOrDefault(value =>
            string.Equals(value, status?.Trim(), StringComparison.OrdinalIgnoreCase));
        if (newStatus is null)
        {
            TempData["SellerError"] = "Choose a valid order status.";
            return RedirectToAction(nameof(SellerOrders));
        }

        var order = await _db.Orders.FirstOrDefaultAsync(o =>
            o.Id == id && o.Lines.Any(line => line.Seller == store.Name));
        if (order is null)
            return NotFound();

        order.Status = newStatus;
        await _db.SaveChangesAsync();
        TempData["SellerMessage"] = $"Order #{order.Id} status changed to {newStatus}.";
        return RedirectToAction(nameof(SellerOrders));
    }

    private async Task<string> NextSkuAsync(SellerStore store)
    {
        var existing = await _db.Products.AsNoTracking()
            .Where(p => p.Seller == store.Name)
            .Select(p => p.Sku)
            .ToListAsync();

        for (var n = existing.Count + 1; ; n++)
        {
            var candidate = $"{store.Code}-{n:000}";
            if (!existing.Contains(candidate, StringComparer.OrdinalIgnoreCase))
                return candidate;
        }
    }
}
