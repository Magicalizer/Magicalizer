using Magicalizer.Filters.Abstractions;

namespace MagicalizerApp.Filters;

/// <summary>
/// Filter for products. Only the conditions that are set are applied.
/// </summary>
public class ProductFilter : IFilter
{
  /// <summary>
  /// Filters by ID.
  /// </summary>
  public IntegerFilter? Id { get; set; }

  /// <summary>
  /// Filters by category.
  /// </summary>
  public CategoryFilter? Category { get; set; }

  /// <summary>
  /// Filters by name.
  /// </summary>
  public StringFilter? Name { get; set; }

  /// <summary>
  /// Filters by price.
  /// </summary>
  public DecimalFilter? Price { get; set; }

  /// <summary>
  /// Filters by creation time.
  /// </summary>
  public DateTimeFilter? Created { get; set; }

  public ProductFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  /// <param name="id">Filters by ID.</param>
  /// <param name="category">Filters by category.</param>
  /// <param name="name">Filters by name.</param>
  /// <param name="price">Filters by price.</param>
  /// <param name="created">Filters by creation time.</param>
  public ProductFilter(IntegerFilter? id = null, CategoryFilter? category = null, StringFilter? name = null, DecimalFilter? price = null, DateTimeFilter? created = null)
  {
    this.Id = id;
    this.Category = category;
    this.Name = name;
    this.Price = price;
    this.Created = created;
  }
}
