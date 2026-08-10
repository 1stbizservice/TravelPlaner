using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Models.Base;
using UserManagement.Utils.Constants;

namespace UserManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class GroupController() : ControllerBase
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