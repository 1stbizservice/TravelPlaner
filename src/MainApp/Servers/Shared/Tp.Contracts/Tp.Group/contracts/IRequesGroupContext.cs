namespace Tp.GroupManagement.Service;

public interface IRequestGroupContext
{
    public Guid? GroupId {get;}
    public void Set(Guid GroupId);
}