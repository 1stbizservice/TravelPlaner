using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagement.Utils.Constants;

namespace UserManagement.Controllers;
[ApiController]
[Route("api/[controller]")]
public class HomeController() : ControllerBase
{
    [HttpGet("Browse")]
    [Authorize(Policy = Policies.SOFT)]
    public IActionResult Browse()
    {
        return Ok("Soft soft");
    }
}