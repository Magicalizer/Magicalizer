using Magicalizer.Data.Entities.Abstractions;

namespace MagicalizerApp.Data.Entities;

/// <summary>
/// Product of the sample app.
/// </summary>
public class Product : IEntity<int>
{
  /// <summary>
  /// Product ID.
  /// </summary>
  public int Id { get; set; }

  /// <summary>
  /// ID of the category of the product.
  /// </summary>
  public int CategoryId { get; set; }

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

  /// <summary>
  /// Category of the product.
  /// </summary>
  public virtual Category? Category { get; set; }
}
