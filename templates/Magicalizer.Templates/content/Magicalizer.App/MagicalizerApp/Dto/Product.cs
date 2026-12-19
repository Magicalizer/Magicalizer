using Magicalizer.Api.Dto.Abstractions;

namespace MagicalizerApp.Api.Dto;

/// <summary>
/// Product of the sample app, with the standard REST API at "v1/products".
/// </summary>
[Magicalized("v1/products")]
public class Product : IDto<Domain.Models.Product>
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
  /// Creates a DTO from the model.
  /// </summary>
  public Product(Domain.Models.Product productModel) : this(productModel, ignoreCategory: false) { }

  /// <summary>
  /// Creates a DTO from the model.
  /// </summary>
  /// <param name="productModel">Model to create the DTO from.</param>
  /// <param name="ignoreCategory">Whether the category is left out (to avoid cyclic references).</param>
  public Product(Domain.Models.Product productModel, bool ignoreCategory = false)
  {
    this.Id = productModel.Id;

    if (!ignoreCategory)
      this.Category = productModel.Category == null ? null : new Category(productModel.Category, ignoreProducts: true);

    this.Name = productModel.Name;
    this.Price = productModel.Price;
    this.Created = productModel.Created;
  }

  /// <inheritdoc/>
  public Domain.Models.Product ToModel()
  {
    return new Domain.Models.Product {
      Id = this.Id,
      Category = this.Category?.ToModel(),
      Name = this.Name,
      Price = this.Price,
      Created = this.Created
    };
  }
}
