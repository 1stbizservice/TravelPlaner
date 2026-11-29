using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using FluentValidation;

namespace Tp.Contracts;
public interface ICurrentUser
{
    int Id { get; }
    string? Email { get; }
    UserTier Tier {get;}
    bool IsAuthenticated { get; }
    string? DeviceId {get;}

    string? Name {get;}
}
public interface IHasId
{
    Guid Id {get;}
}
public record ChangeSet<TEntity>(
    IReadOnlyList<TEntity> Added,  IReadOnlyList<TEntity> Updated, IReadOnlyList<Guid> Deleted
) where TEntity : IHasId;
public static class ChangeSetHelper {
    public static List<T> FindDuplicates<T>(IEnumerable<T> target, IEqualityComparer<T>? comparer = null)
    {
        var seen = new HashSet<T>(comparer);
        var dups = new HashSet<T>(comparer);
        foreach(var element in target)
        {
            if (!seen.Add(element)) dups.Add(element);
        }
        return [.. dups];
    }
    public static List<T> Merge<T>(IEnumerable<T> Current, ChangeSet<T> Changes) where T: IHasId
    {
        var deleted = Changes.Deleted;
        var updated = Changes.Updated.ToDictionary(u=> u.Id);
        return [.. Current
            .Where(c=> !deleted.Contains(c.Id))
            .Select(c=> updated.TryGetValue(c.Id, out var u) ? u : c)
            .Concat(Changes.Added)
        ];
    }
}
public class ChangeSetValidator<T> : AbstractValidator<ChangeSet<T>> where T : IHasId
{
    public ChangeSetValidator()
    {
        RuleFor(cs=> cs).Custom((cs, ctx)=>
        {
            var added = cs.Added.Select(a=> a.Id) ?? [];
            var updated = cs.Updated.Select(u=> u.Id) ?? [];
            var deleted = cs.Deleted ?? [];
            var mergedIds = added.Concat(updated).Concat(deleted);
            var dupIds = ChangeSetHelper.FindDuplicates(mergedIds);
            if (dupIds.Count>0) ctx.AddFailure($"Ids duplicated: {String.Join(",", dupIds)}");
        });
    }
}


public record CreatedDto(Guid Id);

