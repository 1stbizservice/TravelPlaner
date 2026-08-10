using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace UserManagement.Models.Configs;
public class DateTimeInterceptor : SaveChangesInterceptor
{
    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {

        UpdateDatetimeKinds(eventData.Context);
        return base.SavedChangesAsync(eventData, result, cancellationToken);
    }
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        UpdateDatetimeKinds(eventData.Context);
        return base.SavedChanges(eventData, result);
    }
    private void UpdateDatetimeKinds(DbContext dbContext)
    {
        if (dbContext == null) return;
        var entries = dbContext.ChangeTracker.Entries().Where(x=>x.State == EntityState.Added || x.State == EntityState.Modified);
        foreach(var entry in entries)
        {
            foreach(var prop in entry.Properties)
            {
                if(prop.Metadata.ClrType == typeof(DateTime) && entry.CurrentValues != null)
                {
                    var datetime = (DateTime)prop.CurrentValue!;
                    if (datetime.Kind != DateTimeKind.Utc)
                    {
                        prop.CurrentValue = DateTime.SpecifyKind(datetime, DateTimeKind.Utc);
                    }
                }
            }
        }
    }
}