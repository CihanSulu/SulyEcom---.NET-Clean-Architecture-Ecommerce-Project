using Gridify;
using Gridify.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Products
{
    public class ProductCommentRepository : BaseRepository<ProductComment>, IProductCommentRepository
    {
        public ProductCommentRepository(AppDbContext Db) : base(Db) { }

        public async Task<PagedResult<ProductComment>> GetPendingCommentsAsync(PaginationParams paginationParams)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );
            var gridifyResult = await _Db.ProductComments
                .IgnoreQueryFilters()
                .Where(_ => !_.IsDeleted && !_.CommentApproved)
                .OrderByDescending(_ => _.CreateAt).ThenByDescending(_ => _.CommentID)
                .AsNoTracking().GridifyAsync(gridifyQuery);

            return new PagedResult<ProductComment>
            {
                Items = gridifyResult.Data.ToList(),
                TotalItems = gridifyResult.Count,
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }

        public async Task<ProductComment?> GetCommentAsync(int CommentID) =>
            await _Db.ProductComments
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(_ => _.CommentID == CommentID && !_.IsDeleted);

        public async Task<decimal> GetAverageStarAsync(int ProductID)
        {
            var average = await _Db.ProductComments
                .Where(_ => _.CommentProductID == ProductID)
                .AverageAsync(_ => (double?)(int)_.CommentStar);

            return Math.Round((decimal)(average ?? 0), 1, MidpointRounding.AwayFromZero);
        }
    }
}
