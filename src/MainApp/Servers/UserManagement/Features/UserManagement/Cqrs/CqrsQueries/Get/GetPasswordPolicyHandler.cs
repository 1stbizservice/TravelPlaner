using MediatR;
using Microsoft.AspNetCore.Identity;
using Tp.UserManagement.Cqrs.DTOs;
using Tp.UserManagement.Models.App;

namespace Tp.UserManagement.Cqrs.Queries.Get;

public class GetPasswordPolicyHandler(UserManager<AppUser> userManager) : IRequestHandler<GetPasswordPolicyQuery, StringPoliciesDto>
{
    public Task<StringPoliciesDto> Handle(GetPasswordPolicyQuery request, CancellationToken cancellationToken)
    {
        var options = userManager.Options.Password;
        return Task.Run(() => new StringPoliciesDto(
                options.RequireDigit,
                options.RequireUppercase,
                options.RequireLowercase,
                options.RequireNonAlphanumeric,
                options.RequiredLength,
                0,
                options.RequiredUniqueChars),
        cancellationToken);

    }
}