using KASHOP.BLL.Service;
using KASHOP.DAL.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace KASHOP.PL.Areas.Users
{
    [Route("api/user/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class CartsController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CartsController(ICartService cartService, IStringLocalizer<SharedResource> localizer)
        {
            _cartService = cartService;
            _localizer = localizer;
        }
        [HttpPost("add")]
        public IActionResult AddToCart([FromBody]AddToCartRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = _cartService.AddToCart(userId, request);
            return Ok(new { message = _localizer["Success"].Value, cart = result.Result });
        }
        [HttpGet("summary")]
        public IActionResult GetCartSummary([FromQuery] string lang = "en")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = _cartService.GetCartSummaryAsync(userId, lang);
            return Ok(new { message = _localizer["Success"].Value, cartSummary = result.Result });
        }
        [HttpDelete("clear")]
        public IActionResult ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var result = _cartService.ClearCartAsync(userId);
            return Ok(new { message = _localizer["Success"].Value,result.Result });
        }
      



        }
}
