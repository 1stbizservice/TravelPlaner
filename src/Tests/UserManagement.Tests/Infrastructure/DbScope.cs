// [Claude.Agent] TP-47 template. Plumbing only — complete.
using GroupManagement.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Tp.Contracts;
using Tp.GroupManagement.GroupScoped;
using Tp.TripManagement.Data;
using Tp.UserManagement.Data;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Tests.Infrastructure;

/// <summary>
/// One DI scope = one "request" worth of services: the same DbContext instances the app would use.
/// <code>
/// await using var db = App.NewDbScope().AsMember(group.Id, group.OwnerMemberId);
/// db.TripDb.Add(...); await db.TripDb.SaveChangesAsync();
/// </code>
/// Use a NEW scope to read back what you saved, so you see the database and not EF's change tracker.
/// </summary>
public sealed class DbScope(IServiceProvider root) : IAsyncDisposable
{
    private readonly AsyncServiceScope _scope = root.CreateAsyncScope();

    public IServiceProvider Services => _scope.ServiceProvider;

    public UserDbContext UserDb => Services.GetRequiredService<UserDbContext>();
    public GroupDbContext GroupDb => Services.GetRequiredService<GroupDbContext>();
    public TripDbContext TripDb => Services.GetRequiredService<TripDbContext>();
    public UserManager<AppUser> UserManager => Services.GetRequiredService<UserManager<AppUser>>();

    /// <summary>
    /// Does what GroupAuthorBehavior does for a real request: sets the trusted group scope that
    /// TripDbContext's query filters and GroupScopeInterceptor read. Without it, queries on
    /// group-scoped entities return nothing and saves are stamped with Guid.Empty.
    /// </summary>
    public DbScope AsMember(Guid groupId, Guid memberId, int userId, GroupActorRole groupRole)
    {
        Services.GetRequiredService<IGSContext>().Set(groupId, memberId,userId, groupRole);
        return this;
    }

    public ValueTask DisposeAsync() => _scope.DisposeAsync();
}
