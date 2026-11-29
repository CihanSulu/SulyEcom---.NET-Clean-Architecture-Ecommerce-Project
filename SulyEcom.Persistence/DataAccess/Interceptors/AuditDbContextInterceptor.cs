using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Persistence.DataAccess.Interceptors
{
    public class AuditDbContextInterceptor : SaveChangesInterceptor
    {
        private static readonly Dictionary<EntityState, Action<DbContext, IBaseEntity>> Behaviors = new()
        {
            { EntityState.Added, AddBehavior },
            { EntityState.Modified, ModifiedBehavior }
        };
        private static void AddBehavior(DbContext context, IBaseEntity auditEntity)
        {
            auditEntity.CreateAt = DateTime.Now;
            context.Entry(auditEntity).Property(x => x.UpdateAt).IsModified = false;
        }
        private static void ModifiedBehavior(DbContext context, IBaseEntity auditEntity)
        {
            auditEntity.UpdateAt = DateTime.Now;
            context.Entry(auditEntity).Property(x => x.CreateAt).IsModified = false;
        }

        private static void ApplyBehaviors(DbContext context)
        {
            foreach (var entityEntry in context.ChangeTracker.Entries().ToList())
            {
                if (entityEntry.Entity is not IBaseEntity auditEntity) continue;
                // Unchanged, Deleted gibi tanımsız durumlar atlanır
                if (!Behaviors.TryGetValue(entityEntry.State, out var behavior)) continue;
                behavior(context, auditEntity);
            }
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            ApplyBehaviors(eventData.Context!);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            ApplyBehaviors(eventData.Context!);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
