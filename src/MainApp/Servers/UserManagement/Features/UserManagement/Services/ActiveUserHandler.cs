using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.EntityFrameworkCore;
using Tp.AuthenScheme.Policies;
using Tp.Contracts;
using Tp.UserManagement.Data;
using Tp.UserManagement.Services;

namespace Tp.UserManagement.Services.Handler;

public class ActiveUserHandler(UserDbContext dbContext) : StrictUserHandler
{
    protected override async Task<bool> ValidateUser(string email, string deviceId)
    {
        Console.WriteLine($"test {email} - {deviceId}");
        return await dbContext.RefreshTokens.AnyAsync(x=> x.User.Email == email && x.DeviceId == deviceId
                                                && x.User.Status ==  AppUserStatus.ACTIVE
                                                && x.RevokedAt == null);
    }
};

