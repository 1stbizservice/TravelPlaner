using Microsoft.EntityFrameworkCore.Diagnostics;
using Tp.GroupManagement.Entity;
using Tp.GroupManagement.Service;

namespace Tp.GroupManagement.Interceptors;

public class GroupScopeInterceptor(IGroupScopeContext groupScopeContext) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ApplyGroupId(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyGroupId(eventData);
        return base.SavingChanges(eventData, result);
    }
    private void ApplyGroupId(DbContextEventData eventData)
    {
        var entries = eventData.Context!.ChangeTracker.Entries<IGroupScopedEntity>();
        const string groupIdName = nameof(IGroupScopedEntity.GroupId);
        foreach(var entry in entries)
        {
            switch (entry.State)
            {

                case Microsoft.EntityFrameworkCore.EntityState.Added:
                    entry.Property(groupIdName).CurrentValue = GetScopedGroupId();
                    break;
                case Microsoft.EntityFrameworkCore.EntityState.Modified:
                case Microsoft.EntityFrameworkCore.EntityState.Deleted:
                    if (entry.Property<Guid>(groupIdName).CurrentValue != GetScopedGroupId()
                     || entry.Property<Guid>(groupIdName).IsModified)
                    {
                        throw new InvalidOperationException("Tour entity assign invalid groupId");
                    }

                    break;
            }
        }

    }
    private Guid GetScopedGroupId()
    {
        if (groupScopeContext.GroupId == Guid.Empty) throw new InvalidOperationException("Scoped groupId is unset");
        return groupScopeContext.GroupId;
    }

}