using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Tp.Contracts;
using Tp.GroupManagement.Dto;

namespace Tp.GroupManagement.Cqrs.Commands;

public record WriteGroupCommand(GroupWriteDto Payload) : IRequest<CreatedDto>;

public abstract class WriteGroupCommandValidator<TCmd> : AbstractValidator<TCmd> where TCmd : WriteGroupCommand
{
    public WriteGroupCommandValidator()
    {
        RuleFor(x=> x.Payload.Members).NotNull().SetValidator(new ChangeSetValidator<GroupMemberWriteDto>());
        RuleFor(x=> x.Payload.Members).Custom((cs, ctx)=>
        {
           var mergedNames = cs.Added.Select(a=> a.Name).Concat(cs.Updated.Select(u=> u.Name));
           var dupNames = MemberNamePolicy.FindDuplicates(mergedNames);
           if (dupNames.Count > 0) ctx.AddFailure($"Names duplicated {String.Join(",", dupNames)}");
        });

    }
}
public static class MemberNamePolicy
{
    public static IReadOnlyList<string> FindDuplicates(IEnumerable<string> names)
    {
        return ChangeSetHelper.FindDuplicates(names, StringComparer.OrdinalIgnoreCase);
    }
}