using Application.Features.Categories.Create;
using Application.Features.Categories.Dto;
using Application.Features.Categories.Update;
using Application.Features.Products;
using Domain.Entities;

namespace Application.Features.Categories
{
    public static class CategoryMappings
    {
        public static CategoryDto ToDto(this Category category) =>
            new(category.Id, category.Name);

        public static List<CategoryDto> ToDtoList(this IEnumerable<Category> categories) =>
            categories.Select(c => c.ToDto()).ToList();

        public static CategoryWithProductsDto ToWithProductsDto(this Category category) =>
            new(category.Id, category.Name, (category.Products ?? []).ToDtoList());

        public static List<CategoryWithProductsDto> ToWithProductsDtoList(this IEnumerable<Category> categories) =>
            categories.Select(c => c.ToWithProductsDto()).ToList();

        // İsimler küçük harfe çevrilerek kaydedilir; mükerrer kontrolü de aynı şekilde yapılır.
        public static Category ToEntity(this CreateCategoryRequest request) => new()
        {
            Name = request.Name.ToLowerInvariant()
        };

        public static Category ToEntity(this UpdateCategoryRequest request, int id) => new()
        {
            Id = id,
            Name = request.Name.ToLowerInvariant()
        };
    }
}
