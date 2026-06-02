using Microsoft.EntityFrameworkCore;
using Solitaire.Domain.Entities;
using System.Linq.Expressions;

namespace Solitaire.Persistence.Context
{
    public class SolitaireDbContext : DbContext
    {
        public SolitaireDbContext(DbContextOptions<SolitaireDbContext> options) : base(options) { }
        // DbSets for each entity
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Apply configurations from the assembly
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SolitaireDbContext).Assembly);
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(MainBaseEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var deletedProp = Expression.Property(parameter, nameof(MainBaseEntity.IsDeleted));
                    var filter = Expression.Lambda(Expression.Equal(deletedProp, Expression.Constant(false)), parameter);
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(filter);
                }
            }
        }
    }
}
