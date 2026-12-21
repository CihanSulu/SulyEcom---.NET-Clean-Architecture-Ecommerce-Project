using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Products;
using SulyEcom.Application.Models.Products;
using SulyEcom.Domain.Enums.Users;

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

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpGet("comments/pending")]
        public async Task<IActionResult> GetPendingComments([FromQuery] PaginationParams Query)
        {
            var response = await _Service.GetPendingCommentsAsync(Query);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPatch("comments/{CommentID:int:min(1)}/approve")]
        public async Task<IActionResult> ApproveComment(int CommentID)
        {
            var response = await _Service.ApproveComment(CommentID);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("comments/{CommentID:int:min(1)}")]
        public async Task<IActionResult> DeleteComment(int CommentID)
        {
            var response = await _Service.DeleteComment(CommentID);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductRequest Request)
        {
            var response = await _Service.CreateProductAsync(Request);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPut("{Id:int:min(1)}")]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductRequest Request, int Id)
        {
            var response = await _Service.UpdateProductAsync(Request, Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("{Id:int:min(1)}")]
        public async Task<IActionResult> DeleteProduct(int Id)
        {
            var response = await _Service.DeleteProductAsync(Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPost("{Id:int:min(1)}/discounts")]
        public async Task<IActionResult> CreateDiscount([FromBody] ProductDiscountRequest Request, int Id)
        {
            var response = await _Service.CreateDiscountAsync(Request, Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("{Id:int:min(1)}/discounts/{DiscountID:int:min(1)}")]
        public async Task<IActionResult> DeleteDiscount(int Id, int DiscountID)
        {
            var response = await _Service.DeleteDiscountAsync(Id, DiscountID);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPost("{Id:int:min(1)}/images")]
        public async Task<IActionResult> CreateImages([FromForm] ProductImageRequest Request, int Id, CancellationToken cancellationToken)
        {
            var response = await _Service.CreateImagesAsync(Request, Id, cancellationToken);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPatch("{Id:int:min(1)}/images/ranking")]
        public async Task<IActionResult> UpdateImageRanking([FromBody] UpdateProductImageRankingRequest Request, int Id)
        {
            var response = await _Service.UpdateImageRankingAsync(Request, Id);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpPatch("{Id:int:min(1)}/images/{ImageID:int:min(1)}/cover")]
        public async Task<IActionResult> UpdateCoverImage(int Id, int ImageID)
        {
            var response = await _Service.UpdateCoverImageAsync(Id, ImageID);
            return StatusCode((int)response.StatuCode, response);
        }

        [Authorize(Roles = nameof(UserRoleEnum.Admin))]
        [HttpDelete("{Id:int:min(1)}/images/{ImageID:int:min(1)}")]
        public async Task<IActionResult> DeleteImage(int Id, int ImageID)
        {
            var response = await _Service.DeleteImageAsync(Id, ImageID);
            return StatusCode((int)response.StatuCode, response);
        }
    }
}
