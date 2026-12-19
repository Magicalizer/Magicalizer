using Magicalizer.Filters.Abstractions;

namespace MagicalizerApp.Filters;

/// <summary>
/// Filter for categories. Only the conditions that are set are applied.
/// </summary>
public class CategoryFilter : IFilter
{
  /// <summary>
  /// Filters by ID.
  /// </summary>
  public IntegerFilter? Id { get; set; }

  /// <summary>
  /// Filters by name.
  /// </summary>
  public StringFilter? Name { get; set; }

  /// <summary>
  /// Filters by products (any, none, empty, or not empty).
  /// </summary>
  public EnumerableFilter<ProductFilter>? Products { get; set; }

  public CategoryFilter() { }

  /// <summary>
  /// Creates a filter with the given conditions.
  /// </summary>
  /// <param name="id">Filters by ID.</param>
  /// <param name="name">Filters by name.</param>
  /// <param name="products">Filters by products (any, none, empty, or not empty).</param>
  public CategoryFilter(IntegerFilter? id = null, StringFilter? name = null, EnumerableFilter<ProductFilter>? products = null)
  {
    this.Id = id;
    this.Name = name;
    this.Products = products;
  }
}
