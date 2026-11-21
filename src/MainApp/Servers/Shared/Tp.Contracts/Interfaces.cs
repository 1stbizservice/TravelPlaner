using System.ComponentModel;
using System.Globalization;
using System.Linq.Expressions;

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

public record ChangeSet<TEntity>(
    IReadOnlyList<TEntity> Added,  IReadOnlyList<TEntity> Updated, IReadOnlyList<Guid> Deleted
);
public record CreatedDto(Guid Id);

