using System.ComponentModel.DataAnnotations;

namespace ShopSmart.Models;

public class AdminUserEditModel
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    [Display(Name = "Full name")]
    public string DisplayName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;
}

public class AdminSellerEditModel
{
    public int Id { get; set; }

    /// <summary>Read-only: the store name is stored on products and orders.</summary>
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Specialty { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;
}
