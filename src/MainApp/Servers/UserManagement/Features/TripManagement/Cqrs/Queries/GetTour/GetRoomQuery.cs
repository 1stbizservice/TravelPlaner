using System.Collections.Frozen;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.EF.OrderExtension;
using Tp.EF.OrderExtension.Types;
using Tp.GroupManagement.GroupScoped;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;
using TP.EF.OrderExtension.Types;

namespace Tp.TripManagement.Cqrs.Queries;

public record GetRoomQuery(Guid TripId, int PageNumber, int PageSize, IReadOnlyList<SortTerm> SortTerms, GetRoomFilter Filter)
    :  IQueryPage, IQuerySort<Room>, IRequest<PageResultDto<RoomDto>>
{
    private static readonly IReadOnlyDictionary<string, ISortSpec<Room>> Maps = new Dictionary<string, ISortSpec<Room>>
    {
        ["Name"] = new SortSpec<Room, string>((r)=> r.Name),
        ["MemberCount"] = new SortSpec<Room, int>((r) => r.MemberCount),
    }.AsReadOnly();

    public IReadOnlyDictionary<string, ISortSpec<Room>> SortMaps => Maps;
}
public record GetRoomFilter(Guid? RoomId, string? RoomName);
public class GetRoomQueryValidator : AbstractValidator<GetRoomQuery>
{
    public GetRoomQueryValidator()
    {
        Include( new QuerySortValidator<Room>());
        RuleFor(x=>x.PageSize).LessThanOrEqualTo(500);
    }
}

public sealed class GetRoomQueryHandler(TripDbContext dbContext) : IRequestHandler<GetRoomQuery, PageResultDto<RoomDto>>
{
    public async Task<PageResultDto<RoomDto>> Handle(GetRoomQuery request, CancellationToken cancellationToken)
    {
        var tripId = request.TripId;
        var query = dbContext.Rooms.Where(r=> r.TripId ==tripId);
        var filterRoomId = request.Filter.RoomId;
        var filterRoomName = request.Filter.RoomName;
        if (filterRoomId is not null) query = query.Where(r=>r.Id == filterRoomId);
        if (filterRoomName is not null) query = query.Where(r=>r.Name.Contains(filterRoomName));

        query = query.ApplySort(request.SortTerms, request.SortMaps, (r)=> r.Name);

        Console.WriteLine($"BugsSQL : {query.ToQueryString()}");
        return await query.Select(r=> new RoomDto(r.Id, r.Name, r.Members.Select(m=> m.GroupMemberId)))
            .ToPageResultAsync(request.PageNumber, request.PageSize, cancellationToken);
    }
}