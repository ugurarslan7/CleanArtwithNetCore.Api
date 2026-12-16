using Application.Contracts.Persistance;
using Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Persistence
{
    public class GenericRepository<T, TId>(AppDbContext context) : IGenericRepository<T, TId> where T : BaseEntity<TId> where TId : struct
    {
        protected AppDbContext Context = context;

        private readonly DbSet<T> _dbSet = context.Set<T>();

        public Task<bool> AnyAsync(TId id, CancellationToken cancellationToken = default) =>
            _dbSet.AnyAsync(p => p.Id.Equals(id), cancellationToken);

        public async ValueTask AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public ValueTask<T?> GetByIdAsync(TId id, CancellationToken cancellationToken = default)
        {
            return _dbSet.FindAsync([id], cancellationToken);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public IQueryable<T> Where(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).AsNoTracking();
        }

        public Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return _dbSet.AsNoTracking().ToListAsync(cancellationToken);
        }

        public Task<List<T>> GetAllPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            // Skip/Take sıralama olmadan tutarlı sonuç vermez.
            return _dbSet.AsNoTracking().OrderBy(p => p.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        }

        public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return _dbSet.AnyAsync(predicate, cancellationToken);
        }
    }
}
