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
        public async Task<IActionResult> GetAllProducts([FromQuery] string lang = "en")
        {
            var products = await _productService.GetAllProductsUserAsync(lang);
            return Ok(new { massage = _localizer["Success"].Value, products });

        }
       
    }
}
