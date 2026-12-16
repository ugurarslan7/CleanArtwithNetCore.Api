using Domain.Entities;

namespace Application.Contracts.Persistence
{
    public interface ICategoryRepository : IGenericRepository<Category, int>
    {
        Task<Category?> GetCategoryWithProductAsync(int id, CancellationToken cancellationToken = default);
        Task<List<Category>> GetCategoryWithProductAsync(CancellationToken cancellationToken = default);
    }
}
