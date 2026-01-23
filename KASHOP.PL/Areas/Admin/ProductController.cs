using KASHOP.BLL.Service;
using KASHOP.DAL.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Areas.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]

    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ProductController(IProductService productService, IStringLocalizer<SharedResource> localizer)
        {
            _productService = productService;
            _localizer = localizer;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateProduct([FromForm] ProductRequest request)
        {
            var result =await _productService.CreateProductAsync(request);
            
            return Ok(new { massage = _localizer["Success"].Value, result });
        }
        [HttpGet("")]
        public async Task<IActionResult> GetAllProducts([FromQuery] string lang = "en")
        {
            var products = await _productService.GetAllProductsAdminAsync(lang);
            return Ok(new { massage = _localizer["Success"].Value, products });
        }

    }
}
