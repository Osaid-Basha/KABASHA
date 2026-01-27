using KASHOP.BLL.Service;
using KASHOP.DAL.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Stripe.Checkout;
using System.Security.Claims;

namespace KASHOP.PL.Areas.Users
{
    [Route("api/user/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class CheckoutController : ControllerBase
    {
        private readonly ICheckoutService _checkoutService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CheckoutController(ICheckoutService checkoutService, IStringLocalizer<SharedResource> localizer)
        {
            _checkoutService = checkoutService;
            _localizer = localizer;
        }
        [HttpPost("process")]
        public async Task<IActionResult> ProcessCheckout([FromBody] CheckoutRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = await _checkoutService.ProcessPaymentAsync(request,userId);
            if(!result.Success)
            {
                return BadRequest(result);
            }
            return Ok(result);
            
        }
        [HttpGet("success")]
        [AllowAnonymous]
        public async Task<IActionResult> Success([FromQuery] string session_id)
        {
            var response = await _checkoutService.HandelSuccessAsync(session_id);

            if (response != null)
            {
                return Ok(new { message = _localizer["success"].Value ,response});


            }
            return BadRequest(response);
        }
    }
}
