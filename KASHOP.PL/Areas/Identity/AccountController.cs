
using KASHOP.BLL.Service;
using KASHOP.DAL;
using KASHOP.DAL.DTOs.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KASHOP.PL.Areas.Identity
{
    [Route("api/auth/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAuthenticatinService _authenticatinService;

        public AccountController(IAuthenticatinService authenticatinService)
        {
            _authenticatinService = authenticatinService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            var result = await _authenticatinService.RegisterAsync(registerRequest);
            if (result == null)
            {
                return BadRequest("User already exists");
            }
            return Ok(result);

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var result = await _authenticatinService.LoginAsync(loginRequest);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string token, string userId)
        {
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(userId))
            {
                ModelState.AddModelError("token", "The token field is required.");
                ModelState.AddModelError("userId", "The userId field is required.");
                return ValidationProblem();
            }

            var result = await _authenticatinService.ConfirmEmailAsync(token, userId);
            return Ok(result);

        }
        [HttpPost("SendCode")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest request)
        {
            var result = await _authenticatinService.ForgotPasswordAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword(ResetpasswordRequest request)
        {
            var result = await _authenticatinService.ResetPasswordAsync(request);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken(TokenApiModel tokenApiModel)
        {
            var result = await _authenticatinService.RefreshTokenAsync(tokenApiModel);
            if (!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
        }
    }
}
