
using Tp.Policies;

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

public static class AppLockKey
{    public static FormattableString GetXactLockQuery(int key1, int key2) => $"SELECT pg_advisory_xact_lock({key1}, {key2})";
}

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

public interface IIntegrationEvent { Guid EventId { get; } DateTime OccurredAt { get; } }
public interface IIntegrationEventPublisher{
    Task PublishAsync<T>(T evt, CancellationToken ct)  where T : IIntegrationEvent ;
}
public interface IIntegrationEventHandler<in T> where T : IIntegrationEvent{
    Task HandleAsync(T evt, CancellationToken ct);
}

public sealed record GroupDeleted(Guid EventId, DateTime OccurredAt, Guid GroupId) : IIntegrationEvent;      // EventId = DeletionId
public sealed record GroupMembersRemoved(Guid EventId, DateTime OccurredAt, Guid GroupId, IReadOnlyList<Guid> MemberIds) : IIntegrationEvent;


public record GroupCreatedDto(Guid Id);
public record TourCreatedDto(Guid GroupId, Guid TourId);

