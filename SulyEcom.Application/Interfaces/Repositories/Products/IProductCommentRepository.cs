using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Products;

namespace SulyEcom.Application.Interfaces.Repositories.Products
{
    public interface IProductCommentRepository : IBaseRepository<ProductComment>
    {
        Task<PagedResult<ProductComment>> GetPendingCommentsAsync(PaginationParams paginationParams);
        Task<ProductComment?> GetCommentAsync(int CommentID);
        Task<decimal> GetAverageStarAsync(int ProductID);
    }
}
