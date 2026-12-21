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
    public class CouponLogRepository : BaseRepository<CouponLog>, ICouponLogRepository
    {
        public CouponLogRepository(AppDbContext _Db) : base(_Db) { }

        public async Task<PagedResult<CouponLog>> GetCouponLogsAsync(PaginationParams paginationParams, int CouponID)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );
            var gridifyResult = await _Db.CouponLogs
                .IgnoreQueryFilters()
                .Where(_ => !_.IsDeleted && _.CouponLogCouponID == CouponID)
                .Include(_ => _.Coupon)
                .Include(_ => _.Order).ThenInclude(_ => _.ReceiverCity)
                .Include(_ => _.Order).ThenInclude(_ => _.ReceiverDistrict)
                .Include(_ => _.User)
                .OrderByDescending(_ => _.CreateAt).ThenByDescending(_ => _.CouponLogID)
                .AsNoTracking().GridifyAsync(gridifyQuery);

            return new PagedResult<CouponLog>
            {
                Items = gridifyResult.Data.ToList(),
                TotalItems = gridifyResult.Count,
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }
    }
}
