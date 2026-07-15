using loginRegisterJWT.models;
using loginRegisterJWT.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace loginRegisterJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthServic _authServic;

        public AuthController(IAuthServic authServic)
        {
            _authServic = authServic;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterAsync([FromBody] registerModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _authServic.RegisterAsync(model);

            if (!result.isAuth)
                return BadRequest(result.message);

            return Ok(result);

        }
    }
}
