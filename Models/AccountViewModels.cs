using System.ComponentModel.DataAnnotations;

namespace ShopSmart.Models;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

public class RegisterViewModel
{
    [Required, Display(Name = "Full name"), StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(60, MinimumLength = 2)]
    public string City { get; set; } = "Casablanca";

    [Required, DataType(DataType.Password), StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class VendorRegisterViewModel
{
    [Required, Display(Name = "Full name"), StringLength(100, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, Display(Name = "Store name"), StringLength(80, MinimumLength = 2)]
    public string StoreName { get; set; } = string.Empty;

    [Required, StringLength(60, MinimumLength = 2)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(80, MinimumLength = 2)]
    public string Specialty { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ApplyVendorViewModel
{
    [Required, Display(Name = "Store name"), StringLength(80, MinimumLength = 2)]
    public string StoreName { get; set; } = string.Empty;

    [Required, StringLength(60, MinimumLength = 2)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Specialty { get; set; } = string.Empty;

    public SellerStore? Existing { get; set; }
}
