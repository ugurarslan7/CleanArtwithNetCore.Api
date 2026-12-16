using Apı.Filters;
using Microsoft.OpenApi;

namespace Apı.Extensions
{
    public static class SwaggerExtension
    {
        public const string BearerSchemeName = "Bearer";

        public static IServiceCollection AddSwaggerGenExt(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "NetCoreAPIClean.API", Version = "v1" });

                c.AddSecurityDefinition(BearerSchemeName, new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Description = "Token'ı \"Bearer\" yazmadan yapıştırın. Geliştirmede: dotnet user-jwts create --project Apı"
                });

                c.OperationFilter<AuthorizeOperationFilter>();
            });
            return services;
        }

        public static IApplicationBuilder UseSwaggerExt(this IApplicationBuilder app)
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            return app;
        }
    }
}
