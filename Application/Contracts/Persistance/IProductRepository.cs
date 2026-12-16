using Domain.Entities;

namespace Application.Contracts.Persistance
{
    public interface IProductRepository : IGenericRepository<Product, int>
    {
        Task<List<Product>> GetTopPriceProductAsync(int count, CancellationToken cancellationToken = default);

    }
}
