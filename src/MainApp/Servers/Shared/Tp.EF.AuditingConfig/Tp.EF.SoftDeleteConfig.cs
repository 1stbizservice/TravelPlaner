using Microsoft.EntityFrameworkCore;

namespace Tp.EF.SoftDeleteConfig;


public interface ISoftDeleteable
{
    public DateTime? DeletedAt {get;set;}
    public Guid? DeletionId {get;set;}
};


public static class SoftDeleteConfig
{
    public static void ApplySoftDeleteFilter<T>(ModelBuilder modelBuilder) where T : class, ISoftDeleteable {
        modelBuilder.Entity<T>().HasQueryFilter(g=> g.DeletedAt == null);
    }
}