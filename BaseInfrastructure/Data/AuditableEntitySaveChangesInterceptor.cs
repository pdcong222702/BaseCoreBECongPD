using BaseApplication.Interface;
using BaseDomain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BaseInfrastructure.Data
{
    public class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly IIdentityService _identityService;
        public AuditableEntitySaveChangesInterceptor(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            var context = eventData.Context;
            UpdateEntity(context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken)
        {
            var context = eventData.Context;
            UpdateEntity(context);
            return base.SavingChangesAsync(eventData, result);
        }

        public void UpdateEntity(DbContext? context)
        {
            if (context == null) return;

            foreach (var entry in context.ChangeTracker.Entries<BaseTableEntity>())
            {
                if(entry.Entity.id == Guid.Empty)
                {
                    entry.Entity.id = Guid.NewGuid();
                }

                if(entry.State == EntityState.Added)
                {
                    entry.Entity.ngay_tao = DateTime.Now;
                    entry.Entity.nguoi_tao = _identityService.CurrentUser?.tai_khoan;
                }

                if(entry.State == EntityState.Modified || entry.HasChangedOwnedEntities())
                {
                    entry.Entity.ngay_chinh_sua = DateTime.Now;
                    entry.Entity.nguoi_chinh_sua = _identityService.CurrentUser?.tai_khoan;
                }
            }
        }
    }

    public static class ExtensionsEntityEntry
    {
        public static bool HasChangedOwnedEntities(this EntityEntry entityEntry)
        {
            return entityEntry.References.Any(x =>
                                            x.TargetEntry is not null
                                            && x.EntityEntry.Metadata.IsOwned()
                                            && (x.EntityEntry.State == EntityState.Added || x.EntityEntry.State == EntityState.Modified));
        }
    }
}
