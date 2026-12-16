using Application.Contracts.Persistance;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Products
{
    public class ProductRepository(AppDbContext context) : GenericRepository<Product, int>(context), IProductRepository
    {
        public Task<List<Product>> GetTopPriceProductAsync(int count, CancellationToken cancellationToken = default)
        {
            return Context.Products.AsNoTracking().OrderByDescending(p => p.Price).Take(count).ToListAsync(cancellationToken);
        }
    }
}
