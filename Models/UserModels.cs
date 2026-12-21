using System.Security.Claims;

namespace ShopSmart.Models;

/// <summary>Fixed roles: Ids 1, 2 and 3 are seeded once and never change.</summary>
public static class AppRoles
{
    public const int AdminId = 1;
    public const int VendorId = 2;
    public const int CustomerId = 3;

    public const string Admin = "Admin";
    public const string Vendor = "Vendor";
    public const string Customer = "Customer";
}

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<AppUser> Users { get; set; } = new();
}

/// <summary>Simple account row: auto-increment Id, basic profile, hashed password and one role.</summary>
public class AppUser
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Null while a vendor application is awaiting approval.</summary>
    public int? RoleId { get; set; }
    public Role? Role { get; set; }
    public List<SellerStore> Stores { get; set; } = new();
}

public static class AuthClaims
{
    public static ClaimsPrincipal Create(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Email),
            new("display_name", string.IsNullOrWhiteSpace(user.DisplayName) ? user.Email : user.DisplayName),
            new("city", user.City)
        };

        if (!string.IsNullOrWhiteSpace(user.Role?.Name))
            claims.Add(new Claim(ClaimTypes.Role, user.Role.Name));

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "ShopSmartCookie"));
    }
}
