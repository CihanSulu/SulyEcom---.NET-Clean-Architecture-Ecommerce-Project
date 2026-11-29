using SulyEcom.Domain.Entities.Categories;

namespace SulyEcom.Domain.Entities.Coupons
{
    public class CouponCategory
    {
        public int CouponCategoryID { get; set; }
        public Coupon Coupon { get; set; } = default!;
        public int CouponCategoryCouponID { get; set; }
        public Category Category { get; set; } = default!;
        public int CouponCategoryCategoryID { get; set; }
    }
}
