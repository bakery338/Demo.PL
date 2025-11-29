using Demo.BL.Model;
using Demo.BL.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Demo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServices authServices;

        public AuthController(IAuthServices _authServices)
        {
            authServices = _authServices;
        }

        [HttpPost("Login")]

        public async Task <IActionResult> Login(LoginDTO model)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }
            var result = await authServices.LoginAsync(model);

            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }
            return Ok(result);
        }

        [HttpPost("Registration")]

        public async Task<IActionResult> Registration()
        {
            await authServices.RegistrationAsync();
            return Ok();
        }

    }
}
