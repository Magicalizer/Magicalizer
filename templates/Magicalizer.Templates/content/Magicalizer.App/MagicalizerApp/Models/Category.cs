using Magicalizer.Domain.Models.Abstractions;

namespace MagicalizerApp.Domain.Models;

/// <summary>
/// Category of products of the sample app.
/// </summary>
public class Category : IModel<Data.Entities.Category, Filters.CategoryFilter>
{
  /// <summary>
  /// Category ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// Category name (e.g. "Pizza").
  /// </summary>
  public string? Name { get; set; }

  /// <summary>
  /// Products of the category (if they are included).
  /// </summary>
  public IEnumerable<Product>? Products { get; set; }

  public Category() { }

  /// <summary>
  /// Creates a model from the entity.
  /// </summary>
  public Category(Data.Entities.Category categoryEntity)
  {
    this.Id = categoryEntity.Id;
    this.Name = categoryEntity.Name;
    this.Products = categoryEntity.Products?.Select(p => new Product(p));
  }

  /// <inheritdoc/>
  /// <remarks>
  /// The products are saved separately.
  /// </remarks>
  public Data.Entities.Category ToEntity()
  {
    return new Data.Entities.Category {
      Id = this.Id,
      Name = this.Name
    };
  }
}
