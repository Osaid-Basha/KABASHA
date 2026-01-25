using KASHOP.BLL.Service;
using KASHOP.DAL.DTOs.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Areas.Users
{
    [Route("api/user/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public CategoriesController(ICategoryService categoryService, IStringLocalizer<SharedResource> localizer)
        {
            _categoryService = categoryService;
            _localizer = localizer;
        }
        [HttpGet("")]
        public IActionResult index([FromQuery] string lang = "en")
        {
            var categories = _categoryService.GetAllCategoryUserAsync(lang);
            return Ok(new { massage = _localizer["Success"].Value, categories.Result });

        }


      
    }
}
