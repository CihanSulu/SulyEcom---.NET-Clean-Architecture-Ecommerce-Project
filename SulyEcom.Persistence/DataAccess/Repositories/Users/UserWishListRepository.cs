using Gridify;
using Gridify.EntityFramework;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Domain.Entities.Categories;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Users
{
    public class UserWishListRepository : BaseRepository<UserWishList>, IUserWishListRepository
    {
        public UserWishListRepository(AppDbContext _Db) : base(_Db) { }

        public async Task<PagedResult<Product>> GetWishList(PaginationParams paginationParams, int UserID)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );
            var query = _Db.UserWishLists
            .Where(w => w.WishListUserID == UserID)
            .Include(w => w.Product).ThenInclude(p => p.ProductDiscounts)
            .Include(w => w.Product).ThenInclude(p => p.ProductImages)
            .Select(w => w.Product)
            .AsNoTracking();

            var gridifyResult = await query.GridifyAsync(gridifyQuery);

            return new PagedResult<Product>
            {
                Items = gridifyResult.Data.ToList(),
                TotalItems = gridifyResult.Count,
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }
    }
}
