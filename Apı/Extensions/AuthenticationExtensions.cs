using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Apı.Extensions
{
    public static class AuthenticationExtensions
    {
        private const string BearerSection = "Authentication:Schemes:Bearer";

        public static IServiceCollection AddJwtAuthenticationExt(this IServiceCollection services,
            IConfiguration configuration, IHostEnvironment environment)
        {
            // Token doğrulama ayarları (Authority veya SigningKeys, ValidIssuer, ValidAudiences)
            // "Authentication:Schemes:Bearer" bölümünden okunur. Gizli anahtarlar depoya yazılmaz:
            // geliştirmede user-secrets, sunucuda ortam değişkenleri kullanılır.
            if (!environment.IsDevelopment() && !configuration.GetSection(BearerSection).Exists())
            {
                throw new InvalidOperationException($"'{BearerSection}' ayarı bulunamadı.");
            }

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
            services.AddAuthorization();

            return services;
        }
    }
}
