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
    }
}
