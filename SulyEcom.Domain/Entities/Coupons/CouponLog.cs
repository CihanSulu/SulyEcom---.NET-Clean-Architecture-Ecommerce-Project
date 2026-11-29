using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Coupons
{
    public class CouponLog : IBaseEntity
    {
        public int CouponLogID { get; set; }
        public Coupon Coupon { get; set; } = default!;
        public int CouponLogCouponID { get; set; }
        public Order Order { get; set; } = default!;
        public int CouponLogOrderID { get; set; }
        public User? User { get; set; }
        public int? CouponLogUserID { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
