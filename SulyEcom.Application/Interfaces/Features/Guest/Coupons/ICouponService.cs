using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;

namespace SulyEcom.Application.Interfaces.Features.Guest.Coupons
{
    public interface ICouponService
    {
        Task<IBaseResult> GetCoupon(string CouponCode);
    }
}
