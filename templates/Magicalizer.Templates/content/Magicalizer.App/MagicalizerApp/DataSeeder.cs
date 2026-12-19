using MagicalizerApp.Data.Entities;

namespace MagicalizerApp;

/// <summary>
/// Creates the sample categories and products on the first start, so the API returns something right away.
/// </summary>
public class DataSeeder
{
  private readonly AppDbContext dbContext;

  /// <summary>
  /// Creates the seeder.
  /// </summary>
  public DataSeeder(AppDbContext dbContext)
  {
    this.dbContext = dbContext;
  }

  /// <summary>
  /// Creates the sample data if there are no categories yet (so it does nothing on the next starts).
  /// </summary>
  public async Task SeedAsync()
  {
    if (this.dbContext.Categories.Any())
      return;

    DateTime now = DateTime.UtcNow;

    this.dbContext.Categories.AddRange(
      new Category {
        Name = "Pizza",
        Products = [
          new Product { Name = "Margherita", Price = 150m, Created = now },
          new Product { Name = "Pepperoni", Price = 185m, Created = now },
          new Product { Name = "Four cheese", Price = 210m, Created = now }
        ]
      },
      new Category {
        Name = "Drinks",
        Products = [
          new Product { Name = "Cola", Price = 45m, Created = now },
          new Product { Name = "Orange juice", Price = 75m, Created = now }
        ]
      }
    );

    await this.dbContext.SaveChangesAsync();
  }
}
