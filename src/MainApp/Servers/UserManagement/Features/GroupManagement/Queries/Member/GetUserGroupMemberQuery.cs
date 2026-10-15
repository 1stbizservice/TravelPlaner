using GroupManagement.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.Request;
using Tp.GroupManagement.Service;

namespace Tp.GroupManagement.Cqrs.Queries;

public record GetUserGroupMemberQuery() : IRequest<UserGroupMemberDto>, IGroupScopeRequest;

public class GetUserGroupMemberQueryHandler(GroupDbContext dbContext, ICurrentUser currentUser, IGroupScopeContext groupScope) : IRequestHandler<GetUserGroupMemberQuery, UserGroupMemberDto>
{
    public async Task<UserGroupMemberDto> Handle(GetUserGroupMemberQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var query = dbContext.Members.Where(m=> m.UserId == userId && m.GroupId ==groupScope.GroupId);


        return await query
                        .Select(m=> new UserGroupMemberDto(m.Id, m.GroupId, m.Name, m.GroupRole, m.Group.OwnerId == userId))
                        .FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException("UserGroupMember");



    }
}