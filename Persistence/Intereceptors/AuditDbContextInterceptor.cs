using Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Persistence.Intereceptors
{
    public class AuditDbContextInterceptor : SaveChangesInterceptor
    {
        private static readonly Dictionary<EntityState, Action<DbContext, IBaseAuditEntity>> _behavior = new()
        {
            {EntityState.Added,AddBehavior},
            {EntityState.Modified,ModifiedBehavior}
        };

        private static void AddBehavior(DbContext context, IBaseAuditEntity entity)
        {
            entity.Created = DateTime.UtcNow;
            context.Entry(entity).Property(p => p.Updated).IsModified = false;
        }

        private static void ModifiedBehavior(DbContext context, IBaseAuditEntity entity)
        {
            entity.Updated = DateTime.UtcNow;
            context.Entry(entity).Property(p => p.Created).IsModified = false;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            foreach (var item in eventData.Context.ChangeTracker.Entries().ToList())
            {
                if (item.Entity is not IBaseAuditEntity _baseAuditEntity) continue;

                if (item.State is not (EntityState.Added or EntityState.Modified)) continue;

                _behavior[item.State](eventData.Context, _baseAuditEntity);

            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
