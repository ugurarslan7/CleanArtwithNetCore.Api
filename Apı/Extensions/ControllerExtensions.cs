using Apı.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Apı.Extensions
{
    public static class ControllerExtensions
    {
        public static IServiceCollection AddControllerWithFiltersExt(this IServiceCollection services)
        {
            services.AddScoped(typeof(NotFoundFilter<,>));

            // Varsayılan model doğrulama filtresini kapatıyoruz; hataları FluentValidationFilter aynı formatta döner.
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.SuppressModelStateInvalidFilter = true;
            });

            services.AddControllers(options =>
            {
                options.Filters.Add<FluentValidationFilter>();
                options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            });
            return services;
        }
    }
}
