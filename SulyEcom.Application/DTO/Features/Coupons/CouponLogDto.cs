using SulyEcom.Application.DTO.Features.Orders;
using SulyEcom.Application.DTO.Features.Users;

namespace SulyEcom.Application.DTO.Features.Coupons
{
    public class CouponLogDto
    {
        public CouponDto Coupon { get; set; } = default!;
        public OrderDto Order { get; set; } = default!;
        public UserDto? User { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
