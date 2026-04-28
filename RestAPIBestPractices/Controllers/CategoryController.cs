using Microsoft.AspNetCore.Mvc;
using RestAPIBestPractices.Application.Interfaces.Services;
using RestAPIBestPractices.Application.DTOs;

namespace RestAPIBestPractices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            var id = await _service.CreateCategoryAsync(dto);
            return Ok(new { Id = id });
        }
    }
}