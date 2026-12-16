using Application.Features.Categories;
using Application.Features.Products;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Application.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection serviceDescriptors, IConfiguration configuration)
        {
            serviceDescriptors.AddScoped<IProductService, ProductService>();
            serviceDescriptors.AddScoped<ICategoryService, CategoryService>();

            serviceDescriptors.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            serviceDescriptors.AddAutoMapper(Assembly.GetExecutingAssembly());

            return serviceDescriptors;
        }
    }
}
