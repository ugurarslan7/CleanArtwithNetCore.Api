using Application.Features.Products.Create;
using FluentValidation;

namespace Application.Features.Products.Create
{
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductRequestValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty().WithMessage("Ürün ismi gereklidir.")
                .Length(3, 20).WithMessage("Ürün ismi 3 ile 20 karakter arası olmalıdır.");

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Fiyat 0 dan büyük olmalıdır.");


            RuleFor(p => p.CategoryId)
                .GreaterThan(0).WithMessage("Kategori 0 dan büyük olmalıdır.");

            RuleFor(p => p.Stock)
               .InclusiveBetween(1, 100).WithMessage("Stok miktarı 1 ile 100 arasında olmalıdır.");
        }
    }
}
