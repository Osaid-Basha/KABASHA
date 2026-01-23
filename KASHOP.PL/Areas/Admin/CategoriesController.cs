using KASHOP.BLL.Service;
using KASHOP.DAL.DTOs.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace KASHOP.PL.Areas.Admin
{
    [Route("api/admin/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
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
        public IActionResult index([FromQuery] string lang="en" )
        {
            var categories = _categoryService.GetAllCategoryAdminAsync(lang);
            return Ok(new { massage = _localizer["Success"].Value, categories.Result });

        }
        [HttpPost("")]
        public IActionResult create(CategoryRequest request)
        {

            var categories = _categoryService.CreateCategoryAsync(request);
            return Ok(new { massage = _localizer["Success"].Value });

        }
        [HttpDelete("{id}")]
        public IActionResult delete([FromRoute]int id)
        {
            var result = _categoryService.DeleteCategoryAsync(id);
            if (!result.Result.Success)
            {
                return NotFound(new { massage = _localizer["NotFound"].Value, errors = result.Result.Errors });
            }
            return Ok(new {  result.Result.Massege });
        }
        [HttpPatch("{id}")]
        public IActionResult update([FromRoute] int id, [FromBody] CategoryRequest request)
        {
            var result = _categoryService.UpdateCateoryAsync(id, request);
            if (!result.Result.Success)
            {
                return NotFound(new { massage = _localizer["NotFound"].Value, errors = result.Result.Errors });
            }
            return Ok(new { result.Result.Massege });
        }
        [HttpPatch("toggle-status/{id}")]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id)
        {
            var result = await _categoryService.ToggleStatusAsync(id);
            if (!result.Success)
            {
                return BadRequest(new { message = _localizer["Error"].Value, errors = result.Errors });
            }
            return Ok(new { message = _localizer["Success"].Value });
        }
    }
}
