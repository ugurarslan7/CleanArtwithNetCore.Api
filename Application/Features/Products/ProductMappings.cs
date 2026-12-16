using Application.Features.Products.Create;
using Application.Features.Products.Dto;
using Application.Features.Products.Update;
using Domain.Entities;

namespace Application.Features.Products
{
    public static class ProductMappings
    {
        public static ProductDto ToDto(this Product product) =>
            new(product.Id, product.Name, product.Price, product.Stock, product.CategoryId);

        public static List<ProductDto> ToDtoList(this IEnumerable<Product> products) =>
            products.Select(p => p.ToDto()).ToList();

        // İsimler küçük harfe çevrilerek kaydedilir; mükerrer kontrolü de aynı şekilde yapılır.
        public static Product ToEntity(this CreateProductRequest request) => new()
        {
            Name = request.Name.ToLowerInvariant(),
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId
        };

        public static Product ToEntity(this UpdateProductRequest request, int id) => new()
        {
            Id = id,
            Name = request.Name.ToLowerInvariant(),
            Price = request.Price,
            Stock = request.Stock,
            CategoryId = request.CategoryId
        };
    }
}
