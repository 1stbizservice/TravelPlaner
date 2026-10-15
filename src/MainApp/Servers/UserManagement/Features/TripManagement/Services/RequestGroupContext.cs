
using Tp.GroupManagement.Service;

namespace Tp.TripManagement.Services;

public sealed class RequestGroupContext : IRequestGroupContext
{
    public Guid? GroupId {get; private set;}

    public void Set(Guid GroupId) => this.GroupId = this.GroupId is null ? GroupId : throw new InvalidOperationException("GroupId already set");

}