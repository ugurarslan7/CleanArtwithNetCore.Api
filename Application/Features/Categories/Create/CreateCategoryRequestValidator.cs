using FluentValidation;

namespace Application.Features.Categories.Create;

public class CreateCategoryRequestValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(c => c.Name)
            .NotEmpty().WithMessage("Kategori ismi gereklidir.")
            .MaximumLength(150).WithMessage("Kategori ismi en fazla 150 karakter olmalıdır.");
    }
}
