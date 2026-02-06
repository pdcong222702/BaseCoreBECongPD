using BaseDomain.Entities;
using EFCore.BulkExtensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace BaseInfrastructure.Data
{
    public class BaseDbContext<IDbContext> : DbContext where IDbContext : DbContext
    {
        protected readonly AuditableEntitySaveChangesInterceptor _auditableEntitySaveChangesInterceptor;
        public BaseDbContext(DbContextOptions<IDbContext> options, AuditableEntitySaveChangesInterceptor auditableEntitySaveChangesInterceptor)
            : base(options)
        {
            _auditableEntitySaveChangesInterceptor = auditableEntitySaveChangesInterceptor;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var baseEntityType = entityType.ClrType.BaseType;
                if(baseEntityType == typeof(BaseTableEntity))
                {
                    if (entityType.ClrType.IsAssignableTo(typeof(BaseTableEntity)))
                    {
                        var buildersEntity = modelBuilder.Entity(entityType.ClrType);
                        buildersEntity.HasKey(nameof(BaseTableEntity.id));
                        buildersEntity.Property(nameof(BaseTableEntity.id))
                            .ValueGeneratedOnAdd()
                            .HasDefaultValueSql("NEWID()");

                        buildersEntity.Property(nameof(BaseTableEntity.nguoi_tao))
                            .HasMaxLength(250);
                        buildersEntity.Property(nameof(BaseTableEntity.nguoi_chinh_sua))
                            .HasMaxLength(250);

                        buildersEntity.Property(nameof(BaseTableEntity.ngay_tao));
                        buildersEntity.Property(nameof(BaseTableEntity.ngay_chinh_sua));
                    }
                }
            }
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies();
            optionsBuilder.AddInterceptors(_auditableEntitySaveChangesInterceptor);
            base.OnConfiguring(optionsBuilder);
        }
        public void BulkInsert<T>(IList<T> entities, BulkConfig? bulkConfig = null, Action<decimal>? progress = null, Type? type = null) where T : class
        {
            this.BulkInsertAsync(entities, bulkConfig, progress, type).Wait();

        }
        public void BulkUpdate<T>(IList<T> entities, BulkConfig? bulkConfig = null, Action<decimal>? progress = null, Type? type = null) where T : class
        {
            this.BulkUpdateAsync(entities, bulkConfig, progress, type).Wait();
        }
        public DatabaseFacade GetDatabase()
        {
            return this.Database;
        }
    }
}
