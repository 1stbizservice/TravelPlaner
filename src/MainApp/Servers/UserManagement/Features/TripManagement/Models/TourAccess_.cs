namespace Tp.TripManagement.Models;
public sealed record TourAccess(
    Guid TourId, int UserId, Guid GroupMemberId, Guid TourMemberId, bool CanReadOthersAllocation);
public enum TourScopeKind {Tour, Trip, Room, Member, Allocation, Group}
public readonly record struct TourScopeRef(TourScopeKind Kind, Guid Id);
public interface ITourScoped
{
    public TourScopeRef Scope {get;}
}
public interface ITourAccessProvider
{
    public Task<TourAccess> Resolve(TourScopeRef scope, CancellationToken ct);
}