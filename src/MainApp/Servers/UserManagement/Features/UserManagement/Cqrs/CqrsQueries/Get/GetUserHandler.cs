using MediatR;
using Microsoft.AspNetCore.Identity;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.UserManagement.Cqrs.DTOs;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Cqrs.Queries.Get;

public class GetUserSummaryQueryHandler(UserManager<AppUser> userManager) : GetUserQueryHandler<GetUserSummaryQuery, UserSummaryDto>(userManager)
{
    protected override UserSummaryDto GetValue(AppUser user)
    {
        return new UserSummaryDto(user.DisplayName, user.Email!);
    }
}
public class GetUserDetailQueryHandler(UserManager<AppUser> userManager) : GetUserQueryHandler<GetUserDetailQuery, UserDetailDto>(userManager)
{
    protected override UserDetailDto GetValue(AppUser user)
    {
        return new UserDetailDto(user.Tier, user.DisplayName, user.Email!, user.Status, user.CreatedAt);
    }
}

public abstract class GetUserQueryHandler<TQuery, TValue>(UserManager<AppUser> userManager) : IRequestHandler<TQuery, TValue> where TQuery : GetUserQuery<TValue>
{
    protected abstract TValue GetValue(AppUser user);
    public async Task<TValue> Handle(TQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email) ??
            throw new NotFoundException("User");
        return GetValue(user);
    }
}

