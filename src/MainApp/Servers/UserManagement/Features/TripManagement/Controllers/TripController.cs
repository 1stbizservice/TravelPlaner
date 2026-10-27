using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tp.AuthenScheme.Policies;
using Tp.Contracts;
using Tp.Cqrs.Common.Queries;
using Tp.GlobalExceptionHandler;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Cqrs.Queries;
using Tp.TripManagement.Middlewares;
using TP.EF.OrderExtension.Types;
using Tp.GroupManagement.Service;

namespace Tp.TripManagement.Controllers;

[ApiController]
[Route("api/[controller]/{GroupId:guid}")]
[GroupScoped]
public class TourController(ICurrentUser currentUser, ISender sender) : ControllerBase
{
    //api/Tour/{GroupId}
    [HttpGet("", Name = "TourMany")]
    [Authorize(Policy = Policies.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<PageResultDto<TourDto>>> BrowseTour(Guid GroupId, [FromQuery] int pageSize,[FromQuery]  int pageNumber, [FromQuery] List<SortTerm>?  sort, [FromQuery] GetToursFilter filter, CancellationToken ct )
    {
        return await sender.Send(new GetToursQuery(currentUser.Id, GroupId, pageNumber, pageSize, filter, sort ?? []  ), ct);

    }
    [HttpGet("Stat", Name = "TourStat")]
    [Authorize(Policy = Policies.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<TourStatDto>> GetTourStat(CancellationToken ct)
    {
        return await sender.Send(new GetTourStatQuery(), ct);
    }

    //api/Tour/{GroupId}/{TourId}/
    [HttpGet("{TourId:guid}", Name = "Trips")]
    [Authorize(Policy = Policies.SOFT)]
    [GroupScoped]
    public async Task<ActionResult<PageResultDto<TripDto>>> BrowseTrip(Guid TourId, [FromQuery] int pageSize,[FromQuery]  int pageNumber, [FromQuery] List<SortTerm>?  sort, [FromQuery] GetTripsFilter filter, CancellationToken ct)
    {
        return await sender.Send(new GetTripQuery( TourId, filter, pageNumber, pageSize, sort ?? [] ), ct);
    }
    // [HttpPut("/{TourId:guid}")]
    // [Authorize(Policy = Policies.STRICT)]

    // [HttpDelete("/{TourId:guid}")]
    // [Authorize(Policy = Policies.STRICT)]

    // [HttpPost("")]
    // [Authorize(Policy = Policies.STRICT)]


    //api/Tour/{GroupId}/Trip/{TripId}
    [HttpGet("Trip/{TripId:guid}", Name = "Trip")]
    [Authorize(Policy = Policies.SOFT)]
    public async Task<ActionResult<PageResultDto<RoomDto>>> BrowseRoom(Guid TripId, [FromQuery] int pageSize,[FromQuery]  int pageNumber, [FromQuery] List<SortTerm>?  sort, [FromQuery] GetRoomFilter filter, CancellationToken ct)
    {
        return await sender.Send(new GetRoomQuery(TripId, pageNumber, pageSize, sort ?? [], filter), ct);
    }
    // [HttpPut("/Trip/{TripId:guid}")]
    // [Authorize(Policy = Policies.STRICT)]

    // [HttpDelete("/Trip/{TripId:guid}")]
    // [Authorize(Policy = Policies.STRICT)]

    // [HttpPost("/Trip")]
    // [Authorize(Policy = Policies.STRICT)]






    [HttpPost("AddNewGroup")]
    [Authorize(Policy = Policies.STRICT)]
    public StatusCodeHttpResult AddNewGroup()
    {

        return TypedResults.StatusCode(StatusCodes.Status201Created);
    }
    [HttpGet("TestType")]
    public IActionResult TestType([FromQuery] List<SortTerm>? query)
    {
        if (query is  null) return BadRequest();
        Console.WriteLine(query?.GetType());
        query?.ForEach(x=> Console.WriteLine(x));
        return Ok(query);
    }
}

