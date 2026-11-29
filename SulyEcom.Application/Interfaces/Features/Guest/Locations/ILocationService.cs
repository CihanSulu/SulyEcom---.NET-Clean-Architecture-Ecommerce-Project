using SulyEcom.Application.Interfaces.Base;

namespace SulyEcom.Application.Interfaces.Features.Guest.Locations
{
    public interface ILocationService
    {
        Task<IBaseResult> GetCities();
        Task<IBaseResult> GetDistricts(int CityID);
    }
}
