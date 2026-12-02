
using Tp.Policies;

namespace Tp.GroupManagement.GroupScoped;

public interface IGSContext
{
    public Guid GroupId {get;}
    public Guid GroupMemberId {get;}
    public Actor GroupActor {get;}
    public void Set(Guid GroupId, Guid GroupMemberId,  int UserId, GroupActorRole ActorRole );
}

public sealed class GSDefaultContext : IGSContext
{
    public Guid GroupId {get; private set;} = Guid.Empty;

    public Guid GroupMemberId  {get; private set;} = Guid.Empty;

    public Actor GroupActor {get;private set;}

    public void Set(Guid GroupId, Guid GroupMemberId, int UserId, GroupActorRole ActorRole  )
    {

        this.GroupId = GroupId;
        this.GroupMemberId = GroupMemberId;
        this.GroupActor = new Actor(ActorRole, UserId);
    }
}