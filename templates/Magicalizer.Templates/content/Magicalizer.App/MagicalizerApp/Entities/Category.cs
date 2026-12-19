using Magicalizer.Data.Entities.Abstractions;

namespace MagicalizerApp.Data.Entities;

/// <summary>
/// Category of products of the sample app.
/// </summary>
public class Category : IEntity<int>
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
  /// Products of the category.
  /// </summary>
  public virtual ICollection<Product>? Products { get; set; }
}
