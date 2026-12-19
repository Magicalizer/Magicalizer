using Magicalizer.Api.Dto.Abstractions;

namespace MagicalizerApp.Api.Dto;

/// <summary>
/// Category of products of the sample app, with the standard REST API at "v1/categories".
/// </summary>
[Magicalized("v1/categories")]
public class Category : IDto<Domain.Models.Category>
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
  /// Creates a DTO from the model.
  /// </summary>
  public Category(Domain.Models.Category categoryModel) : this(categoryModel, ignoreProducts: false) { }

  /// <summary>
  /// Creates a DTO from the model.
  /// </summary>
  /// <param name="categoryModel">Model to create the DTO from.</param>
  /// <param name="ignoreProducts">Whether the products are left out (to avoid cyclic references).</param>
  public Category(Domain.Models.Category categoryModel, bool ignoreProducts = false)
  {
    this.Id = categoryModel.Id;
    this.Name = categoryModel.Name;

    if (!ignoreProducts)
      this.Products = categoryModel.Products?.Select(p => new Product(p, ignoreCategory: true));
  }

  /// <inheritdoc/>
  public Domain.Models.Category ToModel()
  {
    return new Domain.Models.Category {
      Id = this.Id,
      Name = this.Name,
      Products = this.Products?.Select(p => p.ToModel())
    };
  }
}
