using System.Threading.Tasks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Tp.AuthenScheme.Policies;
using Tp.Contracts;
using Tp.Cqrs.Common.Dtos;
using Tp.GlobalExceptionHandler;
using Tp.TripManagement.Cqrs.Dtos;
using Tp.TripManagement.Cqrs.Queries;

namespace Tp.TripManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TripController(ICurrentUser currentUser, ISender sender) : ControllerBase
{
    [HttpGet("Tour")]
    [Authorize(Policy = Policies.SOFT)]
    public async Task<ActionResult<PageResultDto<TourDto>>> Browse([FromQuery] int pageSize,[FromQuery]  int pageNumber, [FromQuery] List<SortTerm>?  sort, [FromQuery] GetToursFilter filter, CancellationToken ct )
    {
        return await sender.Send(new GetToursQuery(currentUser.Id, pageNumber, pageSize, filter, sort ?? []  ), ct);

    }
    [HttpPost("AddNewGroup")]
    [Authorize(Policy = Policies.STRICT)]
    public StatusCodeHttpResult AddNewGroup()
    {

        return TypedResults.StatusCode(StatusCodes.Status201Created);
    }
}