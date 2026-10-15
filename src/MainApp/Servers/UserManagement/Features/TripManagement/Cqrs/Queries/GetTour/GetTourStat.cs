using MediatR;
using Microsoft.EntityFrameworkCore;
using Tp.GroupManagement.Request;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Data;
using Tp.TripManagement.Models;

namespace Tp.TripManagement.Cqrs.Queries;

public record GetTourStatQuery() : IGroupScopeRequest, IRequest<TourStatDto>;

public class GetTourStatQueryHandler(TripDbContext dbContext) : IRequestHandler<GetTourStatQuery, TourStatDto>
{
    public async Task<TourStatDto> Handle(GetTourStatQuery request, CancellationToken cancellationToken)
    {
        var query = dbContext.Tours.GroupBy(g=>1).Select(g=> new TourStatDto(g.Count()
            , g.Count(s=> s.Status == TourStatus.OnGoing)
            , g.Count(s=> s.Status == TourStatus.Planning)
            , g.Count(s=> s.Status == TourStatus.Archived)
            , g.Max(s=> s.CreatedAt)
        ));
        Console.WriteLine(query.ToQueryString());

        return await query.SingleOrDefaultAsync(cancellationToken) ?? new TourStatDto(0, 0, 0, 0, null);
    }
}