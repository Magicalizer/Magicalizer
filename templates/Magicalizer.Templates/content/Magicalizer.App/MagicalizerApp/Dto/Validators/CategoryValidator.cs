using FluentValidation;
using Magicalizer.Validators.Abstractions;

namespace MagicalizerApp.Api.Dto.Validators;

/// <summary>
/// Validates <see cref="Category"/> DTOs in the API (before they are converted to models).
/// </summary>
public class CategoryValidator : AbstractValidator<Category>
{
  public CategoryValidator()
  {
    this.RuleFor(c => c.Name).NotEmpty().MaximumLength(64);
    this.RuleSet(RuleSetName.Edit, () => {
      this.RuleFor(c => c.Id).NotEmpty();
    });
  }
}
