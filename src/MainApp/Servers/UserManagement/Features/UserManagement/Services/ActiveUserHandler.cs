using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;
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
        var existing = await dbContext.RefreshTokens.Include(rt => rt.User)
            .Select(x=> new {UserStatus = x.User.Status, UserEmail = x.User.Email, DeviceId = x.DeviceId, RevokedAt = x.RevokedAt})
             .FirstOrDefaultAsync(x => x.UserEmail == email && x.DeviceId == deviceId && x.RevokedAt == null)
             ?? throw new UnauthorizedAccessException();
        var userbug = JsonSerializer.Serialize(existing);
        return existing.UserStatus == AppUserStatus.ACTIVE;

    }
};

