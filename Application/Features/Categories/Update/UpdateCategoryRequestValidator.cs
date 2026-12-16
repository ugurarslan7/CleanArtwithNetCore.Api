using FluentValidation;

namespace Application.Features.Categories.Update;

public class UpdateCategoryRequestValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryRequestValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Kategori ismi gereklidir.")
            .MaximumLength(150).WithMessage("Kategori ismi en fazla 150 karakter olmalıdır.");
    }
}
