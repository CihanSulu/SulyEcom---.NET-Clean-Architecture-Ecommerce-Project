using SulyEcom.Domain.Entities.Categories;
using SulyEcom.Domain.Enums.Coupons;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Coupons
{
    public class Coupon : IBaseEntity
    {
        public int CouponID { get; set; }
        public string CouponCode { get; set; } = default!;
        public string? CouponDescription { get; set; }
        public DiscountTypeEnum CouponType { get; set; }
        public decimal CouponValue { get; set; }
        public decimal? CouponMinimumCartTotal { get; set; }
        public bool CouponOnlyIsUser { get; set; }
        public int? CouponUserLimit { get; set; }
        public bool CouponActive { get; set; } = true;
        public int? CouponTotalUsageLimit { get; set; }
        public DateTime? CouponStartDate { get; set; }
        public DateTime? CouponEndDate { get; set; }
        public List<CouponCategory>? CouponCategories { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
