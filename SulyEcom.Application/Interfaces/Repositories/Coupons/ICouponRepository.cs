using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Coupons;

namespace SulyEcom.Application.Interfaces.Repositories.Coupons
{
    public interface ICouponRepository : IBaseRepository<Coupon>
    {
        Task<Coupon?> GetCoupon(string CouponCode);
    }
}
