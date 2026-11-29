using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.User;

namespace SulyEcom.Application.Interfaces.Features.Guest.Users
{
    public interface IUserCartService
    {
        Task<IBaseResult> GetCart();
        Task<IBaseResult> AddOrUpdateCart(UserCartRequest Request);
        Task<IBaseResult> RemoveCart(int ProductID);
    }
}
