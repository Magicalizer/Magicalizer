using FluentValidation;
using Magicalizer.Validators.Abstractions;

namespace MagicalizerApp.Domain.Models.Validators;

/// <summary>
/// Validates <see cref="Category"/> models in the service (before they are saved).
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
