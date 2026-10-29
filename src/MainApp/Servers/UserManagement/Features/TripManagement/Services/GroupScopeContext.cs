using Tp.GroupManagement.GroupScoped;

namespace Tp.TripManagement.Services;

public sealed class GroupScopeContext : IGSContext
{
    public Guid GroupId {get; private set;} = Guid.Empty;

    public Guid GroupMemberId  {get; private set;} = Guid.Empty;

    public void Set(Guid GroupId, Guid GroupMemberId)
    {

        this.GroupId = GroupId;
        this.GroupMemberId = GroupMemberId;
    }
}