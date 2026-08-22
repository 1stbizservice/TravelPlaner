using System.Collections.Frozen;
using System.Linq.Expressions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Ocsp;
using Tp.Contracts;
using Tp.Cqrs.Common.Dtos;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;

namespace Tp.TripManagement.Cqrs.Queries;


public record GetToursQuery(int UserId, int PageNumber, int PageSize, GetToursFilter Filter, IReadOnlyList<SortTerm> Sorts)
    : IPageQuery<Tour>, IRequest<PageResultDto<TourDto>>
{
    public FrozenDictionary<string, ISortSpec<Tour>> SortMaps => new Dictionary<string, ISortSpec<Tour>>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"]      = QuerySort.By<Tour, string>(t => t.Name),
            ["createdAt"] = QuerySort.By<Tour, DateTime>(t => t.CreatedAt),
            ["status"]    = QuerySort.By<Tour, TourStatus>(t => t.Status),
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);
}
public class GetToursQueryValidator : AbstractValidator<GetToursQuery>
{
    public GetToursQueryValidator()
    {
        Include(new PageQueryValidator<GetToursQuery, Tour>());
    }
}

public record GetToursFilter(string? Name, TourStatus? Status, DateTime? CreatedFrom, DateTime? CreatedTo);



public class GetToursHandler(TripDbContext dbContext) : IRequestHandler<GetToursQuery, PageResultDto<TourDto>>
{
    public async Task<PageResultDto<TourDto>> Handle(GetToursQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Tours.AsQueryable();
        var filterName = request.Filter.Name;
        var filterCreatedFrom = request.Filter.CreatedFrom;
        var filterCreatedTo = request.Filter.CreatedTo;
        var filterStatus = request.Filter.Status;

        if (!String.IsNullOrEmpty(filterName)) query = query.Where(t=>t.Name.Contains(filterName));
        if (filterCreatedFrom is not null) query = query.Where(t=>t.CreatedAt >= filterCreatedFrom);
        if (filterCreatedTo is not null) query = query.Where(t=>t.CreatedAt >= filterCreatedTo);
        if (filterStatus is not null) query = query.Where(t=>t.Status == filterStatus);

        query = query.ApplySort(request.Sorts, request.SortMaps, (t)=> t.Id);

        return await query.Select(x=>new TourDto(x.Id, x.Name, x.Status)) .ToPageResultAsync<TourDto>(request.PageNumber, request.PageSize, cancellationToken);


    }
}

