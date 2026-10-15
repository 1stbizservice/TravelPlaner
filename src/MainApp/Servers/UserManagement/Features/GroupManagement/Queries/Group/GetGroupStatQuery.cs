using GroupManagement.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.GlobalExceptionHandler;
using Tp.GroupManagement.Dto;

namespace Tp.GroupManagement.Cqrs.Queries;

public record GetGroupStatQuery() : IRequest<GroupStatDto>;

public class GetGroupStatQueryHandler(GroupDbContext dbContext, ICurrentUser currentUser) : IRequestHandler<GetGroupStatQuery, GroupStatDto>
{
    public async Task<GroupStatDto> Handle(GetGroupStatQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        var query = dbContext.Groups.Where(g=>g.OwnerId == userId || g.Members.Any(m=>m.UserId== userId))
            .GroupBy(g=>g.OwnerId).Select(g=> new GroupStatDto(g.Count(), g.Sum(g=>g.Members.Count), g.Max(g=>g.CreatedAt) ));
        return await query.FirstOrDefaultAsync(cancellationToken) ?? throw new NotFoundException("GroupStat");

    }
}