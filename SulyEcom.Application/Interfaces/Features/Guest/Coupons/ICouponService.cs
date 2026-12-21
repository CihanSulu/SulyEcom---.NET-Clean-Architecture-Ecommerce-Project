using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.Coupons;

namespace SulyEcom.Application.Interfaces.Features.Guest.Coupons
{
    public interface ICouponService
    {
        Task<IBaseResult> GetCoupon(string CouponCode);
        Task<IBaseResult> GetCoupons(PaginationParams Query);
        Task<IBaseResult> GetCouponLogs(PaginationParams Query, int Id);
        Task<IBaseResult> CreateCoupon(CouponRequest Request);
        Task<IBaseResult> UpdateCoupon(CouponRequest Request, int Id);
        Task<IBaseResult> DeleteCoupon(int Id);
    }
}
