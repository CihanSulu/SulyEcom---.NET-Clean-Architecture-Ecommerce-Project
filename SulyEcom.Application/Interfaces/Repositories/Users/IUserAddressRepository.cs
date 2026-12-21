using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.Interfaces.Repositories.Users
{
    public interface IUserAddressRepository : IBaseRepository<UserAddress>
    {
        Task<List<UserAddress>> GetAddresses(int UserID);
        Task<UserAddress?> GetAddress(int UserID, int AddressID);
    }
}
