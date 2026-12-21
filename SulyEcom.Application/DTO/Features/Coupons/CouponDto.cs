using SulyEcom.Domain.Enums.Coupons;

namespace SulyEcom.Application.DTO.Features.Coupons
{
    public class CouponDto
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
        public List<CouponCategoryDto>? CouponCategories { get; set; }
    }
}
