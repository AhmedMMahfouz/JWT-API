using JWTAuthentication.DTO;
using JWTAuthentication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthentication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        #region DI
        private readonly IAccountServices _accountService;
        public AccountController(IAccountServices accountService)
        {
            _accountService = accountService;
        }
        #endregion
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegestrationDTO model)
        {
            var result = await _accountService.RegisterUserAsync(model);
            if (!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Created(string.Empty, result);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO model)
        {
            var result = await _accountService.LoginAsync(model);
            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }
            SetRefreshToken(result.RefreshToken);
            return Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            var refreshToken = Request.Cookies["refreshToken"];
            if (refreshToken is null)
                return BadRequest("No refresh Token");
            var result = await _accountService.RefreshTokenAsync(refreshToken);
            if (!result.IsAuthenticated)
            {
                return BadRequest(result.Message);
            }
            SetRefreshToken(result.RefreshToken);
            return Ok(result);
        }

        [HttpGet("test")]
        [Authorize]
        public IActionResult Test()
        {
            return Ok("Authorized");
        }


        private void SetRefreshToken(string token)
        {
            Response.Cookies.Append("refreshToken", token, new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddDays(7),
                 Secure=true,
                 SameSite = SameSiteMode.Strict

            });
        }
    }
}
