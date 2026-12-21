using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.Products;

namespace SulyEcom.Application.Interfaces.Features.Guest.Products
{
    public interface IProductService
    {
        Task<IBaseResult> GetProductsAsync(PaginationParams Query);
        Task<IBaseResult> GetProductDetailAsync(int Id);
        Task<IBaseResult> GetProductCommentsAsync(PaginationParams Query,int Id);
        Task<IBaseResult> CreateComment(ProductCommentRequest Request,int Id);
        Task<IBaseResult> GetPendingCommentsAsync(PaginationParams Query);
        Task<IBaseResult> ApproveComment(int CommentID);
        Task<IBaseResult> DeleteComment(int CommentID);
        Task<IBaseResult> CreateProductAsync(ProductRequest Request);
        Task<IBaseResult> UpdateProductAsync(ProductRequest Request, int Id);
        Task<IBaseResult> DeleteProductAsync(int Id);
        Task<IBaseResult> CreateDiscountAsync(ProductDiscountRequest Request, int Id);
        Task<IBaseResult> DeleteDiscountAsync(int Id, int DiscountID);
        Task<IBaseResult> CreateImagesAsync(ProductImageRequest Request, int Id, CancellationToken cancellationToken);
        Task<IBaseResult> UpdateImageRankingAsync(UpdateProductImageRankingRequest Request, int Id);
        Task<IBaseResult> UpdateCoverImageAsync(int Id, int ImageID);
        Task<IBaseResult> DeleteImageAsync(int Id, int ImageID);
    }
}
