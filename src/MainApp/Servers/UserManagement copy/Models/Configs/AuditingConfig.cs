using Microsoft.EntityFrameworkCore.Diagnostics;
using UserManagement.Models.Base;

namespace UserManagement.Models.Configs;
public class AuditingInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        UpdateAuditing(eventData);
        return base.SavingChanges(eventData, result);
    }
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        UpdateAuditing(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
    private void UpdateAuditing(DbContextEventData eventData)
    {
        var now = DateTime.UtcNow;
        var entries = eventData.Context!.ChangeTracker.Entries<IAuditable>();
        foreach(var entry in entries)
        {
            switch (entry.State)
            {
                case Microsoft.EntityFrameworkCore.EntityState.Added:
                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = currentUser.Id;
                    break;
                case Microsoft.EntityFrameworkCore.EntityState.Modified:
                    entry.Entity.ModifiedAt = now;
                    entry.Entity.ModifiedBy = currentUser.Id;
                    entry.Property(nameof(IAuditable.CreatedAt)).IsModified = false;
                    entry.Property(nameof(IAuditable.CreatedBy)).IsModified = false;
                    break;
                default:break;
            }
        }
    }
}