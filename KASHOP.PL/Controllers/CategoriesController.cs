using KASHOP.BLL.Service;
using KASHOP.DAL.DATA;
using KASHOP.DAL.DTOs.Request;
using KASHOP.DAL.DTOs.Response;
using KASHOP.DAL.Models;
using KASHOP.DAL.repository;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
   
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly ICategoryRepository _repository;
        private readonly ICategoryService _service;

        public CategoriesController(IStringLocalizer<SharedResource> localizer,ICategoryService service)
        {
            
            _localizer = localizer;
          
            _service = service;
        }
        [HttpGet("")]
        public IActionResult index() {
            var categories =  _service.GetAll();

            return Ok(new { massage = _localizer["Success"].Value, categories });
        }

        [HttpPost("")]
        public IActionResult create(CategoryRequest request) {
            
            var categories = _service.Create(request);
           
            return Ok(new { massage = _localizer["Success"].Value });




        }
    }
}
