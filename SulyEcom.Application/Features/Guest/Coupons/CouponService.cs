using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Coupons;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Coupons;
using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Domain.Constants;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Coupons
{
    public class CouponService(ICouponRepository _CouponRepository, IMapper _Mapper, IMemoryCacheService _Cache) : ICouponService
    {
        public async Task<IBaseResult> GetCoupon(string CouponCode)
        {
            var normalizedCode = CouponCode.Trim().ToUpperInvariant();

            var CacheKey = $"Coupon:c-{normalizedCode}";
            if (_Cache.TryGetValue(CacheKey, out CouponDto? CacheCoupon) && CacheCoupon is not null)
                return BaseResult<CouponDto>.Success(CacheCoupon);

            var Coupon = await _CouponRepository.GetCoupon(normalizedCode);
            if (Coupon is null) return BaseResult.Fail("Kupon bulunamadı.", HttpStatusCode.NotFound);
            var CouponDto = _Mapper.Map<CouponDto>(Coupon);

            var CacheOptions = new MemoryCacheEntryOptions().SetCouponsCachePolicy();
            _Cache.Create(CacheKey, CouponDto, CacheOptions, CacheTags.Coupons);
            return BaseResult<CouponDto>.Success(CouponDto);
        }
    }
}
