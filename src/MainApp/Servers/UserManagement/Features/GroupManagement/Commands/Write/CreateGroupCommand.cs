using System.Data;
using FluentValidation;
using FluentValidation.Results;
using GroupManagement.Data;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.GroupScoped;
using Tp.GroupManagement.Models.Group;

namespace Tp.GroupManagement.Cqrs.Commands;

public record CreateGroupCommand(GroupWriteDto Payload) : WriteGroupCommand(Payload);
public sealed class CreateGroupCommandValidator : WriteGroupCommandValidator<CreateGroupCommand>
{
    public CreateGroupCommandValidator()
    {
        RuleFor(c=>c.Payload.Members.Updated).Empty();
        RuleFor(c=>c.Payload.Members.Deleted).Empty();
        RuleFor(c=>c.Payload.Name).NotNull().NotEmpty();
        RuleFor(c=>c.Payload.Description).NotNull().NotEmpty();
    }
}

public sealed class CreateGroupCommandHandler(GroupDbContext dbContext, ICurrentUser user) : IRequestHandler<CreateGroupCommand, CreatedDto>
{
    public async Task<CreatedDto> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        var payload = request.Payload;
         var newGroup = new AppGroup
        {
            OwnerId = user.Id,
            Name = payload.Name!,
            Description = payload.Description! ,
            Tier = user.Tier,
            Id = Guid.NewGuid()
        };
        var userMemberName =  user.Name?.Trim();
        if (String.IsNullOrWhiteSpace(userMemberName))
        {
            userMemberName = user.Email!.Split('@')[0];
        }
        if (userMemberName.Length > AppBoundaries.UserNameLimit )
        {
            userMemberName = userMemberName[..AppBoundaries.UserNameLimit];
        }


        var userMember = new AppGroupMember
        {
            GroupId = newGroup.Id,
            UserId = user.Id,
            GroupRole = AppMemberRole.PRIMARY,
            Name =userMemberName,
            Id = Guid.NewGuid()
        };
        var addedMembers =  payload.Members.Added.Select(m=>
            new AppGroupMember() {
                  Id = Guid.NewGuid(),
                GroupId = newGroup.Id,
                InvitedEmail = m.Email ?? "",
                GroupRole = m.Role,
                Name = m.Name.Trim()}
        ).Append(userMember).ToList();
        var addedMemberNames = addedMembers.Select(m=> m.Name);
        var invalidNames = MemberNamePolicy.FindInvalidNames(addedMemberNames);
        if (invalidNames.Count > 0) throw new ValidationException([new ValidationFailure("Members", $"Names invalids {String.Join(",", invalidNames)}")]);


        await using var tx = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        await dbContext.Database.ExecuteSqlInterpolatedAsync(
            AppLockKey.GetXactLockQuery(AppLockKey.GroupOwner, user.Id), cancellationToken);


        var current = await dbContext.Groups.Where(g=> g.OwnerId == user.Id).CountAsync(cancellationToken);
        AppBoundaries.EnsureWithInLimit(user.Tier, AppEntity.Group, current, 1, 0);
        AppBoundaries.EnsureWithInLimit(user.Tier, AppEntity.GroupMember, 0, addedMembers.Count, 0);




        dbContext.Groups.Add(newGroup);



        await dbContext.Members.AddRangeAsync(addedMembers, cancellationToken);


        await dbContext.SaveChangesAsync(cancellationToken);
        await tx.CommitAsync(cancellationToken);

        return new CreatedDto(newGroup.Id);
    }
}