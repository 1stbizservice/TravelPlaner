using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Tp.Contracts;
using Tp.Policies;
using Tp.GroupManagement.Dto;

namespace Tp.GroupManagement.Cqrs.Commands;

public record WriteGroupCommand(GroupWriteDto Payload) : IRequest<CreatedDto>;

public class WriteGroupCommandValidator<T> : AbstractValidator<T> where T: WriteGroupCommand
{
    public WriteGroupCommandValidator()
    {
        RuleFor(x=> x.Payload.Name).NotEmpty().MaximumLength(SystemLimit.GroupNameLimit).When(x=> x.Payload.Name is not null);
        RuleFor(x=>x.Payload.Description).NotEmpty().MaximumLength(SystemLimit.GroupDescriptionLimit).When(x=> x.Payload.Description is not null);
    }
}

public static class MemberNamePolicy
{

    public static IReadOnlyList<string> FindInvalidNames(IEnumerable<string> names, int maxLength = SystemLimit.UserNameLimit, IEqualityComparer<string>? comparer = null )
    {
        comparer ??= StringComparer.OrdinalIgnoreCase;
        var seen = new HashSet<string> (comparer);
        var invalids = new List<string>();
        foreach(var name in names)
        {
            var trimmed = name.Trim();
            if(String.IsNullOrWhiteSpace(trimmed))
            {
                invalids.Add(name);
                continue;
            }
            if(trimmed.Length > maxLength)
            {
                invalids.Add(name);
                continue;
            }
            if (!seen.Add(trimmed))
            {
                invalids.Add(name);
                continue;
            }
        }
        return invalids;
    }
}