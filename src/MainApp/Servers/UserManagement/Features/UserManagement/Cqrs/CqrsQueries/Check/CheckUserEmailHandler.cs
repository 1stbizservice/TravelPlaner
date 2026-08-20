using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Cqrs.Queries.Check;

public class CheckUserEmailHanderl(UserManager<AppUser> userManager) : IRequestHandler<CheckUserEmailQuery, bool>
{
    public Task<bool> Handle(CheckUserEmailQuery request, CancellationToken cancellationToken)
    {
        return userManager.Users.AnyAsync(u=>u.Email == request.Email, cancellationToken);
    }
}