using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.Interfaces.Repositories.Users
{
    public interface IUserWishListRepository : IBaseRepository<UserWishList>
    {
        Task<PagedResult<Product>> GetWishList(PaginationParams paginationParams, int UserID);
    }
}
