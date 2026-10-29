namespace Tp.GroupManagement.GroupScoped;

public interface IGSContext
{
    public Guid GroupId {get;}
    public Guid GroupMemberId {get;}
    public void Set(Guid GroupId, Guid GroupMemberId);
}
