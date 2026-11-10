using System.Collections.Frozen;
using FluentValidation;
using GroupManagement.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.EF.OrderExtension;
using Tp.EF.OrderExtension.Types;
using Tp.GroupManagement.Dto;
using Tp.GroupManagement.GroupScoped;
using Tp.GroupManagement.Models.Group;
using TP.EF.OrderExtension.Types;

namespace Tp.GroupManagement.Cqrs.Queries;

public record GetGroupQuery(int PageNumber, int PageSize, IReadOnlyList<SortTerm> SortTerms, GetGroupQueryFilter Filter ) : IQueryPage, IQuerySort<AppGroup>, IRequest<PageResultDto<GroupReadDto>>
{
    private static readonly IReadOnlyDictionary<string, ISortSpec<AppGroup>> Maps = new Dictionary<string,  ISortSpec<AppGroup>>
    {
        ["Name"] = new SortSpec<AppGroup, string>((g)=> g.Name),
        ["CreatedAt"] = new SortSpec<AppGroup, DateTime>((g)=> g.CreatedAt),
        ["-CreatedAt"] = new SortSpec<AppGroup, DateTime>((g)=> g.CreatedAt)
    }.ToFrozenDictionary();
    public IReadOnlyDictionary<string, ISortSpec<AppGroup>> SortMaps => Maps;
}
public record GetGroupQueryFilter(string? Name, DateTime? CreatedAtFrom, DateTime? CreatedAtTo);
public class GetGroupQueryValidator : AbstractValidator<GetGroupQuery>
{
    public GetGroupQueryValidator()
    {
        Include(new QueryPageValidator());
        Include(new QuerySortValidator<AppGroup>());
    }
}
public class GetGroupQueryHandler(GroupDbContext dbContext, ICurrentUser currentUser, IGSContext gsContext) : IRequestHandler<GetGroupQuery, PageResultDto<GroupReadDto>>
{
    public async Task<PageResultDto<GroupReadDto>> Handle(GetGroupQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Groups.Where(g=>g.OwnerId == currentUser.Id || g.Members.Any(m=>m.UserId == currentUser.Id));
        var filterName = request.Filter.Name;
        var filterCreatedAtFrom = request.Filter.CreatedAtFrom;
        var filterCreatedAtTo = request.Filter.CreatedAtTo;
        if (gsContext.GroupId != Guid.Empty)
        {
            query = query.Where(g=> g.Id == gsContext.GroupId);
        }
        if (filterName is not null) query = query.Where(g=> g.Name.ToLower().Contains(filterName.ToLower()));
        if (filterCreatedAtFrom is not null) query = query.Where(g=> g.CreatedAt >= filterCreatedAtFrom);
        if (filterCreatedAtTo is not null) query = query.Where(g=> g.CreatedAt < filterCreatedAtTo);
        query = query.ApplySort(request.SortTerms, request.SortMaps, (g)=> g.CreatedAt);
        return await query.Select(g=> new GroupReadDto(g.Id, g.Name, g.Description, g.Members.Count(), g.CreatedAt )).ToPageResultAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}
