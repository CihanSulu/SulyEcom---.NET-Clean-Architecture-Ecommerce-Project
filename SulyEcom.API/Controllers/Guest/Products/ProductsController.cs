using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Products;
using SulyEcom.Application.Models.Products;

namespace SulyEcom.API.Controllers.Guest.Products
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService _Service) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] PaginationParams Query)
        {
            var response = await _Service.GetProductsAsync(Query);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpGet("{Id:int:min(1)}")]
        public async Task<IActionResult> GetProductDetail(int Id)
        {
            var response = await _Service.GetProductDetailAsync(Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpGet("{Id:int:min(1)}/comments")]
        public async Task<IActionResult> GetProductComments([FromQuery] PaginationParams Query, int Id)
        {
            var response = await _Service.GetProductCommentsAsync(Query, Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [HttpPost("{Id:int:min(1)}/comments")]
        public async Task<IActionResult> CreateProductComment([FromBody] ProductCommentRequest Request, int Id)
        {
            var response = await _Service.CreateComment(Request, Id);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
