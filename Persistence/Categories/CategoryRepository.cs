using Application.Contracts.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Categories
{
    public class CategoryRepository : GenericRepository<Category, int>, ICategoryRepository
    {


        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public Task<Category?> GetCategoryWithProductAsync(int id, CancellationToken cancellationToken = default)
        {
            return Context.Categories.AsNoTracking().Include(p => p.Products).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public IQueryable<Category> GetCategoryWithProduct()
        {
            return Context.Categories.Include(p => p.Products).AsQueryable();
        }

        public Task<List<Category>> GetCategoryWithProductAsync(CancellationToken cancellationToken = default)
        {
            return Context.Categories.AsNoTracking().Include(p => p.Products).ToListAsync(cancellationToken);
        }
    }
}
