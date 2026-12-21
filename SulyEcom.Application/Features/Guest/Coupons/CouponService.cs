using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Coupons;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Coupons;
using SulyEcom.Application.Interfaces.Repositories.Categories;
using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.Coupons;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.Coupons;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Coupons
{
    public class CouponService(
        ICouponRepository _CouponRepository,
        ICouponCategoryRepository _CouponCategoryRepository,
        ICouponLogRepository _CouponLogRepository,
        ICategoryRepository _CategoryRepository,
        IUnitOfWork _UnitOfWork,
        IMapper _Mapper,
        IMemoryCacheService _Cache
        ) : ICouponService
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

        public async Task<IBaseResult> GetCoupons(PaginationParams Query)
        {
            var Coupons = await _CouponRepository.GetCouponsAsync(Query);
            PagedResult<CouponDto> CouponsDto = new PagedResult<CouponDto>()
            {
                Items = _Mapper.Map<List<CouponDto>>(Coupons.Items),
                Page = Coupons.Page,
                PageSize = Coupons.PageSize,
                TotalItems = Coupons.TotalItems,
            };
            return BaseResult<PagedResult<CouponDto>>.Success(CouponsDto);
        }

        public async Task<IBaseResult> GetCouponLogs(PaginationParams Query, int Id)
        {
            if (!await _CouponRepository.AnyAsync(_ => _.CouponID == Id)) return BaseResult.Fail("Kupon bulunamadı.", HttpStatusCode.NotFound);

            var CouponLogs = await _CouponLogRepository.GetCouponLogsAsync(Query, Id);
            PagedResult<CouponLogDto> CouponLogsDto = new PagedResult<CouponLogDto>()
            {
                Items = _Mapper.Map<List<CouponLogDto>>(CouponLogs.Items),
                Page = CouponLogs.Page,
                PageSize = CouponLogs.PageSize,
                TotalItems = CouponLogs.TotalItems,
            };
            return BaseResult<PagedResult<CouponLogDto>>.Success(CouponLogsDto);
        }

        public async Task<IBaseResult> CreateCoupon(CouponRequest Request)
        {
            var CategoryIDs = Request.CategoryIDs?.Distinct().ToList() ?? new List<int>();
            var Error = await CheckCouponAsync(Request, CategoryIDs);
            if (Error is not null) return BaseResult.Fail(Error, HttpStatusCode.BadRequest);

            var NewCoupon = _Mapper.Map<Coupon>(Request);
            NewCoupon.CouponCode = Request.CouponCode.ToUpperInvariant();
            NewCoupon.CouponCategories = CategoryIDs.Select(_ => new CouponCategory { CouponCategoryCategoryID = _ }).ToList();
            await _CouponRepository.AddAsync(NewCoupon);
            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Coupons);
            return BaseResult.Success("Kupon başarıyla eklendi");
        }

        public async Task<IBaseResult> UpdateCoupon(CouponRequest Request, int Id)
        {
            var Coupon = await _CouponRepository.GetByIdAsync(Id);
            if (Coupon is null) return BaseResult.Fail("Kupon bulunamadı.", HttpStatusCode.NotFound);

            var CategoryIDs = Request.CategoryIDs?.Distinct().ToList() ?? new List<int>();
            var Error = await CheckCouponAsync(Request, CategoryIDs, Id);
            if (Error is not null) return BaseResult.Fail(Error, HttpStatusCode.BadRequest);

            _Mapper.Map(Request, Coupon);
            Coupon.CouponCode = Request.CouponCode.ToUpperInvariant();

            var CouponCategories = await _CouponCategoryRepository.GetAllAsync(_ => _.CouponCategoryCouponID == Id);
            foreach (var CouponCategory in CouponCategories.Where(_ => !CategoryIDs.Contains(_.CouponCategoryCategoryID)))
                _CouponCategoryRepository.HardDelete(CouponCategory);
            foreach (var CategoryID in CategoryIDs.Where(id => !CouponCategories.Any(_ => _.CouponCategoryCategoryID == id)))
                await _CouponCategoryRepository.AddAsync(new CouponCategory { CouponCategoryCouponID = Id, CouponCategoryCategoryID = CategoryID });

            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Coupons);
            return BaseResult.Success("Kupon başarıyla güncellendi");
        }

        public async Task<IBaseResult> DeleteCoupon(int Id)
        {
            var Coupon = await _CouponRepository.GetByIdAsync(Id);
            if (Coupon is null) return BaseResult.Fail("Kupon bulunamadı.", HttpStatusCode.NotFound);

            _CouponRepository.Delete(Coupon);
            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Coupons);
            return BaseResult.Success("Kupon başarıyla silindi");
        }

        private async Task<string?> CheckCouponAsync(CouponRequest Request, List<int> CategoryIDs, int Id = 0)
        {
            var CouponCode = Request.CouponCode.ToUpperInvariant();
            if (await _CouponRepository.AnyAsync(_ => _.CouponCode == CouponCode && _.CouponID != Id))
                return "Bu kupon kodu zaten kullanılıyor.";
            if (await _CategoryRepository.CountAsync(_ => CategoryIDs.Contains(_.CategoryID)) != CategoryIDs.Count)
                return "Geçersiz kategori seçimi.";

            return null;
        }
    }
}
