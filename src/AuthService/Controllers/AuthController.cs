
using AuthService.Model;
using AuthService.Serivces;
using AuthService.Serivces.Model;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controller
{
    [ApiController]
    [Route("[controller]")]
    internal class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;
        public AuthController(IAuthServiceFactory factory)
        {
            _authService = factory.Resolve();
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var result = await _authService.Register(request);
            if (result.AuthFalure == AuthFalure.None) return Ok();
            return BadRequest();
        }
    } 

}