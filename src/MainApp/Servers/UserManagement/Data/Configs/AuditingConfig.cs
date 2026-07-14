using Microsoft.EntityFrameworkCore.Diagnostics;
using UserManagement.Models.Base;

namespace UserManagement.Data.Configs;
public class AuditingInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        UpdateAuditing(eventData);
        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
         UpdateAuditing(eventData);
        return base.SavedChanges(eventData, result);
    }
    private void UpdateAuditing(SaveChangesCompletedEventData eventData)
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