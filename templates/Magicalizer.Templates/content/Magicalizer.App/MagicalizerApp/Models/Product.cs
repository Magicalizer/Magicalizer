using Magicalizer.Domain.Models.Abstractions;

namespace MagicalizerApp.Domain.Models;

/// <summary>
/// Product of the sample app.
/// </summary>
public class Product : IModel<Data.Entities.Product, Filters.ProductFilter>
{
  /// <summary>
  /// Product ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Category of the product (only with the ID if it isn't included).
  /// </summary>
  public Category? Category { get; set; }

  /// <summary>
  /// Product name (e.g. "4 seasons").
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// Price.
  /// </summary>
  public decimal Price { get; set; }

  /// <summary>
  /// Creation time (UTC).
  /// </summary>
  public DateTime Created { get; set; }

  public Product() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public Product(Data.Entities.Product productEntity)
  {
    this.Id = productEntity.Id;
    this.Category = productEntity.Category == null ? new Category { Id = productEntity.CategoryId } : new Category(productEntity.Category);
    this.Name = productEntity.Name;
    this.Price = productEntity.Price;
    this.Created = productEntity.Created;
  }

  /// <inheritdoc/>
  /// <remarks>
  /// The category is saved by its ID only. A new product gets the current time as its creation time.
  /// </remarks>
  public Data.Entities.Product ToEntity()
  {
    return new Data.Entities.Product {
      Id = this.Id,
      CategoryId = this.Category == null ? 0 : this.Category.Id,
      Name = this.Name,
      Price = this.Price,
      Created = this.Created == DateTime.MinValue ? DateTime.UtcNow : this.Created
    };
  }
}
