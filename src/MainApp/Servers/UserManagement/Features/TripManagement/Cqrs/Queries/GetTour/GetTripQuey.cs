using System.Collections.Frozen;
using System.Linq.Expressions;
using System.Security.Cryptography;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Tp.Contracts.Group;
using Tp.Cqrs.Common.Queries;
using Tp.EF.OrderExtension;
using Tp.EF.OrderExtension.Types;
using Tp.GroupManagement.Request;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;
using TP.EF.OrderExtension.Types;

namespace Tp.TripManagement.Cqrs.Queries;

public record GetTripsFilter(Guid? TripId, string? Location, DateOnly? DateFrom, DateOnly? DateTo);
public record GetTripQuery( Guid TourId, GetTripsFilter? Filter, int PageNumber, int PageSize, IReadOnlyList<SortTerm> SortTerms)
    :  IGroupScopeRequest, IQueryPage, IQuerySort<Trip>, IRequest<PageResultDto<TripDto>>
{
    private readonly IReadOnlyDictionary<string, ISortSpec<Trip>> Maps = new Dictionary<string, ISortSpec<Trip>>
    {
        ["location"] = new SortSpec<Trip, string>(t=>t.Location),
        ["dateFrom"] = new SortSpec<Trip, DateOnly>(t=>t.DateFrom),
        ["dateTo"] = new  SortSpec<Trip, DateOnly>(t=>t.DateFrom),
    }.ToFrozenDictionary();
    public IReadOnlyDictionary<string, ISortSpec<Trip>> SortMaps => this.Maps;
}
public class GetTripsQueryValidator : AbstractValidator<GetTripQuery>
{
    public GetTripsQueryValidator()
    {
        Include(new QueryPageValidator());
        Include(new QuerySortValidator<Trip>());
    }
}
public class GetTripsQueryHandler(TripDbContext dbContext) : IRequestHandler<GetTripQuery, PageResultDto<TripDto>>
{
    public async Task<PageResultDto<TripDto>> Handle(GetTripQuery request, CancellationToken cancellationToken)
    {

        var filterTripId = request.Filter?.TripId;
        var filterLocation = request.Filter?.Location;
        var filterDateFrom = request.Filter?.DateFrom;
        var filterDateTo = request.Filter?.DateTo;

        var query = dbContext.Trips.AsNoTracking().Where(t=> t.TourId == request.TourId);

        if (filterTripId is not null) query = query.Where(t=>t.Id == filterTripId);
        if (filterLocation is not null) query = query.Where(t=>t.Location.ToLower().Contains(filterLocation.ToLower()));
        if (filterDateFrom is not null) query = query.Where(t=>t.DateFrom >= filterDateFrom);
        if (filterDateTo is not null) query = query.Where(t=>t.DateTo <= filterDateTo);

        var join = query.ApplySort<Trip, Guid>(request.SortTerms, request.SortMaps, (t)=> t.Id).Select(trip => new TripDto(
            trip.Id, trip.Location, trip.DateFrom, trip.DateTo, new TripAllocSummaryDto(trip.Id
                , trip.Rooms.Count(), trip.Rooms.Sum(room => room.Members.Count()))
        ));


        return await join.ToPageResultAsync(request.PageNumber, request.PageSize, cancellationToken);

    }



}

