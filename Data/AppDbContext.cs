using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ShopSmart.Models;

namespace ShopSmart.Data;

/// <summary>
/// Simple schema: Users (with one Role), Roles (fixed 1/2/3), and the marketplace
/// tables. Every primary key is an auto-increment integer starting at 1.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<SellerStore> Sellers => Set<SellerStore>();
    public DbSet<OrderRecord> Orders => Set<OrderRecord>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        ConfigureUser(builder.Entity<AppUser>());
        ConfigureRole(builder.Entity<Role>());
        ConfigureProduct(builder.Entity<Product>());
        ConfigureSeller(builder.Entity<SellerStore>());
        ConfigureOrder(builder.Entity<OrderRecord>());
        ConfigureOrderLine(builder.Entity<OrderLine>());
    }

    private static void ConfigureUser(EntityTypeBuilder<AppUser> b)
    {
        b.ToTable("Users");
        b.HasKey(u => u.Id);
        b.Property(u => u.DisplayName).HasMaxLength(100).IsRequired();
        b.Property(u => u.Email).HasMaxLength(255).IsRequired();
        b.HasIndex(u => u.Email).IsUnique();
        b.Property(u => u.City).HasMaxLength(60).IsRequired();
        b.Property(u => u.PasswordHash).HasMaxLength(500).IsRequired();
        b.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(u => u.RoleId);
    }

    private static void ConfigureRole(EntityTypeBuilder<Role> b)
    {
        b.ToTable("Roles");
        b.HasKey(r => r.Id);
        b.Property(r => r.Id).ValueGeneratedNever();
        b.Property(r => r.Name).HasMaxLength(20).IsRequired();
        b.HasIndex(r => r.Name).IsUnique();
    }

    private static void ConfigureProduct(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products");
        b.HasKey(p => p.Id);
        b.Property(p => p.Sku).HasMaxLength(64);
        b.Property(p => p.Title).HasMaxLength(200).IsRequired();
        b.Property(p => p.Category).HasMaxLength(80);
        b.Property(p => p.Seller).HasMaxLength(120);
        b.Property(p => p.Brand).HasMaxLength(120);
        b.Property(p => p.City).HasMaxLength(60);
        b.Property(p => p.ImageUrl).HasMaxLength(500);
        b.Property(p => p.Status).HasMaxLength(20);
        b.Property(p => p.Price).HasPrecision(18, 2);
        b.Property(p => p.OriginalPrice).HasPrecision(18, 2);
        b.Property(p => p.Description).HasMaxLength(2000);

        // Gallery URLs are stored as a JSON array in a longtext column.
        var converter = new ValueConverter<List<string>, string>(
            value => JsonSerializer.Serialize(value ?? new List<string>(), (JsonSerializerOptions?)null),
            value => string.IsNullOrWhiteSpace(value)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(value, (JsonSerializerOptions?)null) ?? new List<string>());
        var comparer = new ValueComparer<List<string>>(
            (a, b) => a != null && b != null && a.SequenceEqual(b),
            value => value == null ? 0 : value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item.GetHashCode())),
            value => value == null ? new List<string>() : value.ToList());
        b.Property(p => p.ImageUrls)
            .HasConversion(converter, comparer)
            .HasColumnName("ImageUrls")
            .HasColumnType("longtext");

        b.HasIndex(p => p.Seller);
        b.HasIndex(p => p.Category);
        b.HasIndex(p => p.Status);
    }

    private static void ConfigureSeller(EntityTypeBuilder<SellerStore> b)
    {
        b.ToTable("Sellers");
        b.HasKey(s => s.Id);
        b.Property(s => s.Name).HasMaxLength(120).IsRequired();
        b.Property(s => s.Code).HasMaxLength(8);
        b.Property(s => s.City).HasMaxLength(60);
        b.Property(s => s.Specialty).HasMaxLength(120);
        b.Property(s => s.Status).HasMaxLength(20).IsRequired();
        b.HasOne(s => s.Owner)
            .WithMany(u => u.Stores)
            .HasForeignKey(s => s.OwnerId)
            .OnDelete(DeleteBehavior.SetNull);
        b.HasIndex(s => s.OwnerId);
        b.HasIndex(s => s.Name);
        b.HasIndex(s => s.Status);
    }

    private static void ConfigureOrder(EntityTypeBuilder<OrderRecord> b)
    {
        b.ToTable("Orders");
        b.HasKey(o => o.Id);
        b.Property(o => o.Date).HasMaxLength(40);
        b.Property(o => o.CustomerName).HasMaxLength(160);
        b.Property(o => o.City).HasMaxLength(60);
        b.Property(o => o.Seller).HasMaxLength(400);
        b.Property(o => o.Status).HasMaxLength(30);
        b.Property(o => o.PaymentMethod).HasMaxLength(20);
        b.Property(o => o.Total).HasPrecision(18, 2);
        b.HasOne<AppUser>()
            .WithMany()
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.SetNull);
        b.HasIndex(o => o.CustomerId);
        b.HasMany(o => o.Lines)
            .WithOne(l => l.Order)
            .HasForeignKey(l => l.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    private static void ConfigureOrderLine(EntityTypeBuilder<OrderLine> b)
    {
        b.ToTable("OrderLines");
        b.HasKey(l => l.Id);
        b.Property(l => l.ProductTitle).HasMaxLength(200);
        b.Property(l => l.Seller).HasMaxLength(120);
        b.Property(l => l.UnitPrice).HasPrecision(18, 2);
        b.Property(l => l.LineTotal).HasPrecision(18, 2);
        b.HasIndex(l => l.OrderId);
        b.HasIndex(l => l.Seller);
    }
}
