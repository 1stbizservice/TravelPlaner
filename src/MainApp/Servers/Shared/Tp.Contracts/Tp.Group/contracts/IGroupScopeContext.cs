using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Tp.GroupManagement.Entity;

namespace Tp.GroupManagement.Service;

public interface IGroupScopeContext
{
    //trusted groupId, set by pipline behavior (or throw if out of current user scope)
    public Guid GroupId {get;}
    public Guid GroupMemberId {get;}
    public void Set(Guid GroupId, Guid GroupMemberId);
}

public abstract class IGroupDbContext(IGroupScopeContext GroupContext, DbContextOptions options) : DbContext(options)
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
    protected static readonly MethodInfo ApplyFilterMethod = typeof(IGroupDbContext).GetMethod(nameof(ApplyGroupIdQueryFilter), BindingFlags.NonPublic | BindingFlags.Instance)!;
    protected void ApplyGroupIdQueryFilter<T>(ModelBuilder modelBuilder) where T: class, IGroupScopedEntity
    {
        modelBuilder.Entity<T>().HasQueryFilter( e=>e.GroupId == CurrentGroupId);
    }
}