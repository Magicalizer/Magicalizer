using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace MagicalizerApp.Data.Entities;

/// <summary>
/// Database context of the app: the categories and the products.
/// </summary>
public class AppDbContext : DbContext
{
  /// <summary>
  /// Categories of products.
  /// </summary>
  public DbSet<Category> Categories { get; set; }

  /// <summary>
  /// Products.
  /// </summary>
  public DbSet<Product> Products { get; set; }

  /// <summary>
  /// Creates the database context.
  /// </summary>
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  /// <inheritdoc/>
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<Category>(etb => {
      etb.HasKey(e => e.Id);
      etb.Property(e => e.Name).IsRequired().HasMaxLength(64);
      etb.ToTable("Categories");
    });

    modelBuilder.Entity<Product>(etb => {
      etb.HasKey(e => e.Id);
      etb.Property(e => e.Name).IsRequired().HasMaxLength(64);
      etb.Property(e => e.Created).Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
      etb.HasOne(e => e.Category).WithMany(e => e.Products).HasForeignKey(e => e.CategoryId);
      etb.ToTable("Products");
    });

    base.OnModelCreating(modelBuilder);
  }
}
