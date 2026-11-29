using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;

namespace SulyEcom.Application.Interfaces.Features.Guest.Users
{
    public interface IUserWishListService
    {
        Task<IBaseResult> GetWishlist(PaginationParams Query);
        Task<IBaseResult> RemoveWishList(int ProductID);
        Task<IBaseResult> AddWishList(int ProductID);
    }
}
