using System.Collections.Frozen;
using System.Linq.Expressions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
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


public record GetToursQuery(int UserId, Guid GroupId, int PageNumber, int PageSize, GetToursFilter Filter, IReadOnlyList<SortTerm> SortTerms)
    :  IGroupScopeRequest, IQueryPage, IQuerySort<Tour>, IRequest<PageResultDto<TourDto>>
{
    private static IReadOnlyDictionary<string, ISortSpec<Tour>> Maps => new Dictionary<string, ISortSpec<Tour>>
    {
         ["name"] = new SortSpec<Tour, string>((t)=> t.Name),
         ["status"] =  new SortSpec<Tour, TourStatus>((t)=> t.Status),
         ["createdAt"] =  new SortSpec<Tour, DateTime>((t)=> t.CreatedAt),
    }.ToFrozenDictionary();

    public IReadOnlyDictionary<string, ISortSpec<Tour>> SortMaps => Maps;
}
public class GetToursQueryValidator : AbstractValidator<GetToursQuery>
{
    public GetToursQueryValidator()
    {
        Include(new QueryPageValidator());
        Include( new QuerySortValidator<Tour>());
    }
}

public record GetToursFilter(Guid? TourId, string? Name, TourStatus? Status, DateTime? CreatedFrom, DateTime? CreatedTo);



public class GetToursHandler(TripDbContext dbContext) : IRequestHandler<GetToursQuery, PageResultDto<TourDto>>
{
    public async Task<PageResultDto<TourDto>> Handle(GetToursQuery request, CancellationToken cancellationToken)
    {

        var tours = dbContext.Tours.AsQueryable().AsNoTracking();
        // var trips = dbContext.Trips.AsQueryable();

        // var group  = tours
        //     .ApplySort<Tour, Guid>(request.SortTerms, request.SortMaps, (tour) => tour.Id)
        //     .GroupJoin(trips, tour => tour.Id,trip => trip.TourId, (tour, tripGroup)=> new
        // {
        //     Id = tour.Id, Name = tour.Name, ImageUrl = tour.ImageUrl, Status = tour.Status, CreatedAt = tour.CreatedAt
        //     , Trips = tripGroup.Count()
        //     , FirstTripAt = tripGroup.Any() ? tripGroup.Min(t=> (DateOnly?)t.DateFrom) : null
        //     , LastTripAt = tripGroup.Any() ? tripGroup.Max(t=> (DateOnly?)t.DateTo) : null
        // });

        // /*

        // */

        var filterName = request.Filter.Name;
        var filterCreatedFrom = request.Filter.CreatedFrom;
        var filterCreatedTo = request.Filter.CreatedTo;
        var filterStatus = request.Filter.Status;
        var filterTourId = request.Filter.TourId;

        if (!String.IsNullOrEmpty(filterName)) tours = tours.Where(t=>t.Name.Contains(filterName));
        if (filterCreatedFrom is not null) tours = tours.Where(t=>t.CreatedAt >= filterCreatedFrom);
        if (filterCreatedTo is not null) tours = tours.Where(t=>t.CreatedAt >= filterCreatedTo);
        if (filterStatus is not null) tours = tours.Where(t=>t.Status == filterStatus);
        if (filterTourId is not null) tours = tours.Where(t=>t.Id == filterTourId);




        return await tours.ApplySort<Tour, Guid>(request.SortTerms, request.SortMaps, (tour) => tour.Id)
            .Select(a => new TourDto(a.Id,  a.ImageUrl,a.Name, a.Status, a.CreatedAt, a.Trips.Count()
                , a.Trips.Min(t => (DateOnly?)t.DateFrom), a.Trips.Max(t => (DateOnly?)t.DateTo) )
            )
            .ToPageResultAsync<TourDto>(request.PageNumber, request.PageSize, cancellationToken);



    }
}

