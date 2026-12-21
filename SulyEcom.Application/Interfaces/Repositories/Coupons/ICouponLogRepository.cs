using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Coupons;

namespace SulyEcom.Application.Interfaces.Repositories.Coupons
{
    public interface ICouponLogRepository : IBaseRepository<CouponLog>
    {
        Task<PagedResult<CouponLog>> GetCouponLogsAsync(PaginationParams paginationParams, int CouponID);
    }
}
