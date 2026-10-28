using System.Collections.Frozen;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;

namespace Tp.AuthenGlobalHandler;

public sealed class IdentityGlobalExceptionHandler(ILogger<IdentityGlobalExceptionHandler> logger) : GlobalExceptionHandler<EnumerableException<IdentityError>>(logger)
{
    protected override IEnumerable<AppError> GetAppErrors(EnumerableException<IdentityError> exception)
    {
        return exception.Errors.Where(x=> SafeCodes.Contains(x.Code)).Select(x=> new AppError(x.Code, x.Description));
    }
    protected override ErrorCodeStatus GetErrorCodeStatus()
    {
        return new ErrorCodeStatus("InvalidUser", 400);
    }
}
sealed class SafeCodes
{
    private static readonly FrozenSet<string> Values = new[]
    {
        nameof(IdentityErrorDescriber.PasswordTooShort),
        nameof(IdentityErrorDescriber.PasswordRequiresDigit),
        nameof(IdentityErrorDescriber.PasswordRequiresUpper),
        nameof(IdentityErrorDescriber.InvalidEmail),
        nameof(IdentityErrorDescriber.DuplicateEmail),
        nameof(IdentityErrorDescriber.PasswordRequiresLower),
        nameof(IdentityErrorDescriber.PasswordRequiresNonAlphanumeric)
    }.ToFrozenSet();

    public static bool Contains(string code) => Values.Contains(code);
}

