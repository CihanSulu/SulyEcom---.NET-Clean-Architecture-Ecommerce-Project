using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.User;

namespace SulyEcom.Application.Interfaces.Features.Guest.Users
{
    public interface IUserAddressService
    {
        Task<IBaseResult> GetAddresses();
        Task<IBaseResult> GetAddress(int Id);
        Task<IBaseResult> CreateAddress(UserAddressRequest Request);
        Task<IBaseResult> UpdateAddress(UserAddressRequest Request, int Id);
        Task<IBaseResult> DeleteAddress(int Id);
    }
}
