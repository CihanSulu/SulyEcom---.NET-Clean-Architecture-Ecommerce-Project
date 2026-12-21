using Gridify;
using Gridify.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Coupons
{
    public class CouponRepository : BaseRepository<Coupon>, ICouponRepository
    {
        public CouponRepository(AppDbContext _Db) : base(_Db) { }

        public Task<Coupon?> GetCoupon(string CouponCode) =>
            _Db.Coupons.Where(_ => _.CouponCode == CouponCode)
            .Include(_ => _.CouponCategories!)
                .ThenInclude(_ => _.Category)
                    .ThenInclude(_ => _.SubCategories)
            .AsNoTracking()
            .FirstOrDefaultAsync();

        public async Task<PagedResult<Coupon>> GetCouponsAsync(PaginationParams paginationParams)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );
            var gridifyResult = await _Db.Coupons
                .Include(_ => _.CouponCategories!).ThenInclude(_ => _.Category)
                .OrderByDescending(_ => _.CreateAt).ThenByDescending(_ => _.CouponID)
                .AsNoTracking().GridifyAsync(gridifyQuery);

            return new PagedResult<Coupon>
            {
                Items = gridifyResult.Data.ToList(),
                TotalItems = gridifyResult.Count,
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }
    }
}
