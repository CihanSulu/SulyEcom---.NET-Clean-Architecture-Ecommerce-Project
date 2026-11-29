using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Locations;
using SulyEcom.Application.DTO.Features.Slider;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Locations;
using SulyEcom.Application.Interfaces.Repositories.Locations;
using SulyEcom.Domain.Constants;

namespace SulyEcom.Application.Features.Guest.Locations
{
    public class LocationService(ICityRepository _CityRepository,IDistrictRepository _DistrictRepository,IMapper _Mapper, IMemoryCacheService _Cache) : ILocationService
    {
        public async Task<IBaseResult> GetCities()
        {
            var CacheKey = $"cities";
            if (_Cache.TryGetValue(CacheKey, out List<CityDto>? CachedCities) && CachedCities is not null)
                return BaseResult<List<CityDto>>.Success(CachedCities);

            var Cities = await _CityRepository.GetAllAsync();
            var CitiesDto = _Mapper.Map<List<CityDto>>(Cities);
            var CacheOptions = new MemoryCacheEntryOptions().SetLocationsCachePolicy();
            _Cache.Create(CacheKey, CitiesDto, CacheOptions, CacheTags.Locations);

            return BaseResult<List<CityDto>>.Success(CitiesDto);
        }

        public async Task<IBaseResult> GetDistricts(int CityID)
        {
            var CacheKey = $"districts:id-{CityID}";
            if (_Cache.TryGetValue(CacheKey, out List<DistrictDto>? CachedDistricts) && CachedDistricts is not null)
                return BaseResult<List<DistrictDto>>.Success(CachedDistricts);

            var Districts = await _DistrictRepository.GetAllAsync(_ => _.DistrictCityID == CityID);
            var DistrictsDto = _Mapper.Map<List<DistrictDto>>(Districts);
            var CacheOptions = new MemoryCacheEntryOptions().SetLocationsCachePolicy();
            _Cache.Create(CacheKey, DistrictsDto, CacheOptions, CacheTags.Locations);

            return BaseResult<List<DistrictDto>>.Success(DistrictsDto);
        }
    }
}
