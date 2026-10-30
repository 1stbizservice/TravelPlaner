namespace Tp.GroupManagement.GroupScoped;

public interface IGSContext
{
    public Guid GroupId {get;}
    public Guid GroupMemberId {get;}
    public void Set(Guid GroupId, Guid GroupMemberId);
}

public sealed class GSDefaultContext : IGSContext
{
    public Guid GroupId {get; private set;} = Guid.Empty;

    public Guid GroupMemberId  {get; private set;} = Guid.Empty;

    public void Set(Guid GroupId, Guid GroupMemberId)
    {

        this.GroupId = GroupId;
        this.GroupMemberId = GroupMemberId;
    }
}