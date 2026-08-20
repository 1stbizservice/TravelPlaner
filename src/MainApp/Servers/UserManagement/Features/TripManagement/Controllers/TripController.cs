using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Tp.AuthenScheme.Policies;

namespace Tp.TripManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TripController() : ControllerBase
{
    [HttpGet("Browse")]
    [Authorize(Policy = Policies.SOFT)]
    public IActionResult Browse()
    {
        return Ok("Soft soft");
    }
    [HttpPost("AddNewGroup")]
    [Authorize(Policy = Policies.STRICT)]
    public StatusCodeHttpResult AddNewGroup()
    {

        return TypedResults.StatusCode(StatusCodes.Status201Created);
    }
}