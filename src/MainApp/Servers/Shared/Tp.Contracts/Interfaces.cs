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
}

