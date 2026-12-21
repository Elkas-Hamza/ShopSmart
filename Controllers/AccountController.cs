using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopSmart.Data;
using ShopSmart.Models;

namespace ShopSmart.Controllers;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<AppUser> _passwordHasher;

    public AccountController(AppDbContext db, IPasswordHasher<AppUser> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    private int? CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out var id) ? id : null;
    }

    private async Task SignInAsync(AppUser user, bool persistent)
    {
        // Reload with the role so the cookie gets the right role claim.
        var signedIn = await _db.Users.AsNoTracking().Include(u => u.Role).FirstAsync(u => u.Id == user.Id);
        var principal = AuthClaims.Create(signedIn);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = persistent });
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Shop");
        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim();
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Email == email);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, model.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);
            await _db.SaveChangesAsync();
        }

        await SignInAsync(user, model.RememberMe);

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return LocalRedirect(model.ReturnUrl);

        var role = user.Role?.Name;
        if (role == AppRoles.Admin)
            return RedirectToAction("Admin", "Portals");
        if (role == AppRoles.Vendor)
            return RedirectToAction("Seller", "Portals");
        if (role != AppRoles.Customer && await _db.Sellers.AnyAsync(s => s.OwnerId == user.Id))
            return RedirectToAction(nameof(Apply));
        return RedirectToAction("Index", "Shop");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Shop");
        return View(new RegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim();
        if (await _db.Users.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");

        if (!ModelState.IsValid)
            return View(model);

        var user = new AppUser
        {
            Email = email,
            DisplayName = model.FullName.Trim(),
            City = model.City.Trim(),
            RoleId = AppRoles.CustomerId
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);

        try
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
            return View(model);
        }

        await SignInAsync(user, persistent: false);
        TempData["AccountMessage"] = "Your customer account has been created.";
        return RedirectToAction("Index", "Shop");
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult RegisterVendor()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectSignedInUser();
        return View(new VendorRegisterViewModel());
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> RegisterVendor(VendorRegisterViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectSignedInUser();

        if (!ModelState.IsValid)
            return View(model);

        var email = model.Email.Trim();
        var storeName = model.StoreName.Trim();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
        if (await _db.Sellers.AnyAsync(s => s.Name == storeName && s.Status != "Rejected"))
            ModelState.AddModelError(nameof(model.StoreName), "A store with this name already exists on ShopSmart.");

        if (!ModelState.IsValid)
            return View(model);

        // RoleId stays null until an administrator approves the store.
        var user = new AppUser
        {
            Email = email,
            DisplayName = model.FullName.Trim(),
            City = model.City.Trim(),
            RoleId = null
        };
        user.PasswordHash = _passwordHasher.HashPassword(user, model.Password);
        user.Stores.Add(new SellerStore
        {
            Name = storeName,
            Code = BuildStoreCode(storeName),
            City = model.City.Trim(),
            Specialty = model.Specialty.Trim(),
            Status = "Pending",
            Rating = 0,
            ReviewCount = 0
        });

        _db.Users.Add(user);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Could not create your store application. Please try again.");
            return View(model);
        }

        await SignInAsync(user, persistent: false);
        TempData["ApplyMessage"] = "Your vendor account and store application were created. An administrator will review it shortly.";
        return RedirectToAction(nameof(Apply));
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Index", "Shop");
    }

    [AllowAnonymous]
    public IActionResult AccessDenied() => View();

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Apply()
    {
        var userId = CurrentUserId() ?? 0;
        var user = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        var mine = await _db.Sellers.AsNoTracking().Where(s => s.OwnerId == userId).ToListAsync();
        var existing = mine.FirstOrDefault(s => s.Status == "Pending")
            ?? mine.FirstOrDefault(s => s.Status == "Approved")
            ?? mine.OrderByDescending(s => s.Id).FirstOrDefault();

        return View(new ApplyVendorViewModel
        {
            City = user?.City ?? string.Empty,
            Existing = existing
        });
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Apply(ApplyVendorViewModel model)
    {
        var userId = CurrentUserId() ?? 0;
        var mine = await _db.Sellers.Where(s => s.OwnerId == userId).ToListAsync();
        var active = mine.FirstOrDefault(s => s.Status is "Pending" or "Approved");
        if (active is not null)
            ModelState.AddModelError(string.Empty, "You already have a seller application in progress or an approved store.");

        var storeName = model.StoreName.Trim();
        if (await _db.Sellers.AnyAsync(s => s.Name == storeName && s.Status != "Rejected"))
            ModelState.AddModelError(nameof(model.StoreName), "A store with this name already exists on ShopSmart.");

        if (!ModelState.IsValid)
        {
            model.Existing = active ?? mine.OrderByDescending(s => s.Id).FirstOrDefault();
            return View(model);
        }

        _db.Sellers.Add(new SellerStore
        {
            Name = storeName,
            Code = BuildStoreCode(storeName),
            City = model.City.Trim(),
            Specialty = model.Specialty.Trim(),
            Status = "Pending",
            Rating = 0,
            ReviewCount = 0,
            OwnerId = userId
        });
        await _db.SaveChangesAsync();

        TempData["ApplyMessage"] = "Your seller application was submitted. An administrator will review it shortly.";
        return RedirectToAction(nameof(Apply));
    }

    private IActionResult RedirectSignedInUser()
    {
        if (User.IsInRole(AppRoles.Admin))
            return RedirectToAction("Admin", "Portals");
        if (User.IsInRole(AppRoles.Vendor))
            return RedirectToAction("Seller", "Portals");
        // Signed-in customers (and pending applicants) apply from their account.
        return RedirectToAction(nameof(Apply));
    }

    private static string BuildStoreCode(string storeName)
    {
        var code = string.Concat(storeName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(part => char.ToUpperInvariant(part[0])));
        if (string.IsNullOrEmpty(code))
            code = "SS";
        return code[..Math.Min(2, code.Length)];
    }
}
