using Application.Contracts.Persistance;
using Domain.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Categories;
using Persistence.Intereceptors;
using Persistence.Products;

namespace Persistence.Extensions
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddRepositories(this IServiceCollection serviceDescriptors, IConfiguration configuration)
        {

            serviceDescriptors.AddDbContext<AppDbContext>(option =>
            {
                var connectionString = configuration.GetSection(ConnectionStringOption.Key)
                    .Get<ConnectionStringOption>()?.SqlServer;

                if (string.IsNullOrWhiteSpace(connectionString))
                {
                    throw new InvalidOperationException(
                        $"'{ConnectionStringOption.Key}:{nameof(ConnectionStringOption.SqlServer)}' ayarı bulunamadı.");
                }

                option.UseSqlServer(connectionString,
                    sqlServerOptionsAction =>
                    {
                        sqlServerOptionsAction.MigrationsAssembly(typeof(PersistanceAssembly).Assembly.FullName);
                    });
                option.AddInterceptors(new AuditDbContextInterceptor());
            });

            serviceDescriptors.AddScoped<IProductRepository, ProductRepository>();
            serviceDescriptors.AddScoped<ICategoryRepository, CategoryRepository>();
            serviceDescriptors.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            serviceDescriptors.AddScoped<IUnitOfWork, UnitOfWork>();
            return serviceDescriptors;
        }
    }
}
