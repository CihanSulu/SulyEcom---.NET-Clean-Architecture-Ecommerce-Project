using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Categories;

namespace SulyEcom.API.Controllers.Guest.Categories
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryService _CategoryService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var response = await _CategoryService.GetCategories();
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpGet("{Id:int:min(1)}")]
        public async Task<IActionResult> GetCategoriesWDetails([FromQuery] PaginationParams Query,int Id)
        {
            var response = await _CategoryService.GetCategoryDetail(Query, Id);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
