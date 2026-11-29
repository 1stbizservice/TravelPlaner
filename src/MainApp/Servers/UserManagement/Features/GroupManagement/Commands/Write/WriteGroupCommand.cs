using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Tp.Contracts;
using Tp.GroupManagement.Dto;

namespace Tp.GroupManagement.Cqrs.Commands;

public record WriteGroupCommand(GroupWriteDto Payload) : IRequest<CreatedDto>;

public static class MemberNamePolicy
{
    public static IReadOnlyList<string> FindDuplicates(IEnumerable<string> names)
    {
        return ChangeSetHelper.FindDuplicates(names, StringComparer.OrdinalIgnoreCase);
    }
    public static IReadOnlyList<string> FindInvalidNames(IEnumerable<string> names, int maxLength = 40, IEqualityComparer<string>? comparer = null )
    {
        comparer ??= StringComparer.OrdinalIgnoreCase;
        var seen = new HashSet<string> ();
        var invalids = new List<string>();
        foreach(var name in names)
        {
            if(String.IsNullOrWhiteSpace(name))
            {
                invalids.Add(name);
                continue;
            }
            if(name.Length > maxLength)
            {
                invalids.Add(name);
                continue;
            }
            if (!seen.Add(name))
            {
                invalids.Add(name);
                continue;
            }
        }
        return invalids;
    }
}