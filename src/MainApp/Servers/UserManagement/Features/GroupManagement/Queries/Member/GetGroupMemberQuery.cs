using System.Collections.Frozen;
using FluentValidation;
using GroupManagement.Data;
using MediatR;
using Tp.Cqrs.Common.Queries;
using Tp.EF.OrderExtension;
using Tp.EF.OrderExtension.Types;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.Models.Group;
using Tp.GroupManagement.GroupScoped;
using TP.EF.OrderExtension.Types;
using Tp.Contracts;

namespace Tp.GroupManagement.Cqrs.Queries;

public record GetGroupMemberQueryFilter(string? Name, AppMemberRole? Role);
public record GetGroupMemberQuery( int PageNumber, int PageSize, IReadOnlyList<SortTerm> Sorts, GetGroupMemberQueryFilter Filter) : IQueryPage, IQuerySort<AppGroupMember>, IRequest<PageResultDto<GroupMemberReadDto>>
{
    private readonly static IReadOnlyDictionary<string, ISortSpec<AppGroupMember>> Maps = new Dictionary<string,  ISortSpec<AppGroupMember>>
    {
        ["Name"] = new SortSpec<AppGroupMember, string>((m)=> m.Name),
        ["Role"] = new SortSpec<AppGroupMember, AppMemberRole>((m)=> m.GroupRole)
    }.ToFrozenDictionary();
    public IReadOnlyList<SortTerm> SortTerms => Sorts;
    public IReadOnlyDictionary<string, ISortSpec<AppGroupMember>> SortMaps => Maps;
}
public class GetGroupMemberQueryValidator : AbstractValidator<GetGroupMemberQuery>
{
    public GetGroupMemberQueryValidator()
    {
        Include(new QueryPageValidator());
        Include(new QuerySortValidator<AppGroupMember>());
    }
}
public class GetGroupMemberQueryHandler(GroupDbContext dbContext, IGSContext groupScope) : IRequestHandler<GetGroupMemberQuery, PageResultDto<GroupMemberReadDto>>
{
    public async Task<PageResultDto<GroupMemberReadDto>> Handle(GetGroupMemberQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Members.Where(m=>m.GroupId ==groupScope.GroupId);
        var filterMemberName = request.Filter.Name;
        var filterRole = request.Filter.Role;
        if (filterMemberName is not null) query = query.Where(m=>m.Name.ToLower().Contains(filterMemberName.ToLower()));
        if (filterRole is not null) query = query.Where(m=>m.GroupRole == filterRole);

        query = query.ApplySort(request.SortTerms, request.SortMaps, (m)=> m.Name);
        return await query.Select(m=> new GroupMemberReadDto(m.Id, m.GroupId, m.Name, m.GroupRole, m.UserId, m.InvitedEmail)).ToPageResultAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
