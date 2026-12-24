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
    public Task<IActionResult> Admin() => AdminPageAsync("dashboard");

    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> AdminRequests() => AdminPageAsync("requests");

    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> AdminVendors() => AdminPageAsync("vendors");

    [Authorize(Roles = AppRoles.Admin)]
    public Task<IActionResult> AdminUsers() => AdminPageAsync("users");

    private async Task<IActionResult> AdminPageAsync(string section)
    {
        ViewData["AdminSection"] = section;
        return View("Admin", await BuildAdminModelAsync());
    }

    private async Task<AdminDashboardViewModel> BuildAdminModelAsync()
    {
        var model = new AdminDashboardViewModel
        {
            ProductCount = await _db.Products.CountAsync(),
            OrderCount = await _db.Orders.CountAsync(),
            PendingRequestCount = await _db.Sellers.CountAsync(s => s.Status == "Pending"),
            RegisteredSellerCount = await _db.Sellers.CountAsync(s => s.Status == "Approved"),
            UserCount = await _db.Users.CountAsync(),
            Users = await _db.Users.AsNoTracking()
                .Include(u => u.Role)
                .OrderBy(u => u.DisplayName)
                .ToListAsync(),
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
        return model;
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> EditUser(int id)
    {
        var user = await _db.Users.AsNoTracking().Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == id);
        if (user is null)
            return NotFound();

        return View(new AdminUserEditModel
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            City = user.City,
            RoleName = user.Role?.Name ?? "No role yet"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> EditUser(AdminUserEditModel model)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == model.Id);
        if (user is null)
            return NotFound();

        model.Email = model.Email.Trim();
        model.RoleName = user.Role?.Name ?? "No role yet";
        if (!ModelState.IsValid)
            return View(model);

        var emailTaken = await _db.Users.AnyAsync(u => u.Email == model.Email && u.Id != model.Id);
        if (emailTaken)
        {
            ModelState.AddModelError(nameof(model.Email), "This email is already used by another account.");
            return View(model);
        }

        user.DisplayName = model.DisplayName.Trim();
        user.Email = model.Email;
        user.City = model.City?.Trim() ?? string.Empty;
        await _db.SaveChangesAsync();

        TempData["AdminMessage"] = $"Contact details of '{user.DisplayName}' were updated.";
        return RedirectToAction(nameof(AdminUsers));
    }

    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> EditSeller(int id)
    {
        var store = await _db.Sellers.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id);
        if (store is null)
            return NotFound();

        return View(new AdminSellerEditModel
        {
            Id = store.Id,
            Name = store.Name,
            Code = store.Code,
            City = store.City,
            Specialty = store.Specialty,
            Status = store.Status
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> EditSeller(AdminSellerEditModel model)
    {
        var store = await _db.Sellers.FirstOrDefaultAsync(s => s.Id == model.Id);
        if (store is null)
            return NotFound();

        model.Name = store.Name;
        model.Code = store.Code;
        model.Status = store.Status;
        if (!ModelState.IsValid)
            return View(model);

        store.City = model.City.Trim();
        store.Specialty = model.Specialty.Trim();
        await _db.SaveChangesAsync();

        TempData["AdminMessage"] = $"Details of '{store.Name}' were updated.";
        return RedirectToAction(nameof(AdminVendors));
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

        return RedirectToAction(nameof(AdminRequests));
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
