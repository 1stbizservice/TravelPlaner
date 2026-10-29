using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Tp.GroupManagement.GroupScoped;


public abstract class IGSDbContext(IGSContext GroupContext, DbContextOptions options) : DbContext(options)
{
    public Guid CurrentGroupId => GroupContext.GroupId ;
    protected abstract void ConfigureModelOnCreating(ModelBuilder modelBuilder);

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        ConfigureModelOnCreating(modelBuilder);
        RegisterQueryFilter(modelBuilder);

    }

    protected void RegisterQueryFilter(ModelBuilder modelBuilder)
    {
        foreach(var entityType in modelBuilder.Model.GetEntityTypes())
        {
           if (typeof(IGroupScopedEntity).IsAssignableFrom(entityType.ClrType))
            {
                ApplyFilterMethod.MakeGenericMethod(entityType.ClrType).Invoke(this, [modelBuilder]);
            }
        }
    }
    protected static readonly MethodInfo ApplyFilterMethod = typeof(IGSDbContext).GetMethod(nameof(ApplyGroupIdQueryFilter), BindingFlags.NonPublic | BindingFlags.Instance)!;
    protected void ApplyGroupIdQueryFilter<T>(ModelBuilder modelBuilder) where T: class, IGroupScopedEntity
    {
        modelBuilder.Entity<T>().HasQueryFilter( e=>e.GroupId == CurrentGroupId);
    }
}