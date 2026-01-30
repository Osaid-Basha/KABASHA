using KASHOP.BLL.Service;
using KASHOP.DAL.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Areas.Users
{
    [Route("api/user/[controller]")]
    [ApiController]
    

    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ProductController(IProductService productService, IStringLocalizer<SharedResource> localizer)
        {
            _productService = productService;
            _localizer = localizer;
        }


        [HttpGet("")]
        public async Task<IActionResult> GetAllProducts([FromQuery] string lang = "en", [FromQuery] int page = 1, [FromQuery] int limit = 3, [FromQuery] string search = null, [FromQuery] string? description = null)
        {
            {
                var products = await _productService.GetAllProductsUserAsync(lang, page, limit, search, description);
                return Ok(new { massage = _localizer["Success"].Value, products });

            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductDetails([FromRoute] int id, [FromQuery] string lang = "en")
        {
            var productDetails = await _productService.GetUserDetails(lang, id);
            return Ok(new { massage = _localizer["Success"].Value, productDetails });
        }




    }
}
