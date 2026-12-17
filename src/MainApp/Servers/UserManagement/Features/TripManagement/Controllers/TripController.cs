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
using TP.EF.OrderExtension.Types;
using Tp.GroupManagement.GroupScoped;
using Tp.TripManagement.Cqrs.Commands;

namespace Tp.TripManagement.Controllers;

[ApiController]
[Route("api/[controller]/{GroupId:guid}")]
[GroupScoped]
public class TourController(ICurrentUser currentUser, ISender sender) : ControllerBase
{
    //api/Tour/{GroupId}
    [HttpGet("", Name = "TourMany")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    public async Task<ActionResult<PageResultDto<TourReadDto>>> BrowseTour(Guid GroupId, [FromQuery] int pageSize,[FromQuery]  int pageNumber, [FromQuery] List<SortTerm>?  sort, [FromQuery] GetToursFilter filter, CancellationToken ct )
    {
        return await sender.Send(new GetToursQuery(currentUser.Id, GroupId, pageNumber, pageSize, filter, sort ?? []  ), ct);

    }
    [HttpGet("Stat", Name = "TourStat")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    public async Task<ActionResult<TourStatDto>> GetTourStat(CancellationToken ct)
    {
        return await sender.Send(new GetTourStatQuery(), ct);
    }

    //api/Tour/{GroupId}/{TourId}/
    [HttpGet("{TourId:guid}", Name = "Trips")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    public async Task<ActionResult<PageResultDto<TripReadDto>>> BrowseTrip(Guid TourId, [FromQuery] int pageSize,[FromQuery]  int pageNumber, [FromQuery] List<SortTerm>?  sort, [FromQuery] GetTripsFilter filter, CancellationToken ct)
    {
        return await sender.Send(new GetTripQuery( TourId, filter, pageNumber, pageSize, sort ?? [] ), ct);
    }


    //api/Tour/{GroupId}/Trip/{TripId}
    [HttpGet("Trip/{TripId:guid}", Name = "Trip")]
    [Authorize(Policy = AuthenOpt.SOFT)]
    public async Task<ActionResult<PageResultDto<RoomReadDto>>> BrowseRoom(Guid TripId, [FromQuery] int pageSize,[FromQuery]  int pageNumber, [FromQuery] List<SortTerm>?  sort, [FromQuery] GetRoomFilter filter, CancellationToken ct)
    {
        return await sender.Send(new GetRoomQuery(TripId, pageNumber, pageSize, sort ?? [], filter), ct);
    }


    [HttpPost("", Name = "CreateTour")]
    [Authorize(Policy = AuthenOpt.STRICT)]
    public async Task<ActionResult<GroupCreatedDto>> Create([FromBody] TourWriteDto payload, CancellationToken ct)
    {
        var result = await sender.Send(new CreateTourCommand(payload), ct);
        return CreatedAtAction(nameof(BrowseTrip) , new {GroupId = result.GroupId, TourId = result.TourId}, result );
    }

    [HttpPatch("", Name = "UpdateTour")]
    [Authorize(Policy = AuthenOpt.STRICT)]
    public async Task<NoContent> Update([FromBody] TourWriteDto payload, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    [HttpDelete("",  Name = "DeleteTour")]
    [Authorize(Policy = AuthenOpt.STRICT)]
    public async Task<NoContent> Delete( CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}

