using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Categories;
using SulyEcom.Application.Models.Categories;
using SulyEcom.Domain.Enums.Users;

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

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromForm] CategoryRequest Request, CancellationToken cancellationToken)
        {
            var response = await _CategoryService.CreateCategoryAsync(Request, cancellationToken);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPut("{Id:int:min(1)}")]
        public async Task<IActionResult> UpdateCategory([FromForm] CategoryRequest Request, int Id, CancellationToken cancellationToken)
        {
            var response = await _CategoryService.UpdateCategoryAsync(Request, Id, cancellationToken);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("{Id:int:min(1)}")]
        public async Task<IActionResult> DeleteCategory(int Id)
        {
            var response = await _CategoryService.DeleteCategoryAsync(Id);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
