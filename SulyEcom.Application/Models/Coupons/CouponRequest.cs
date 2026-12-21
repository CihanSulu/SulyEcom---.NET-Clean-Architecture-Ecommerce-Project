using SulyEcom.Domain.Enums.Coupons;

namespace SulyEcom.Application.Models.Coupons;
public record CouponRequest(
    string CouponCode,
    string? CouponDescription,
    DiscountTypeEnum CouponType,
    decimal CouponValue,
    decimal? CouponMinimumCartTotal,
    bool CouponOnlyIsUser,
    int? CouponUserLimit,
    bool CouponActive,
    int? CouponTotalUsageLimit,
    DateTime? CouponStartDate,
    DateTime? CouponEndDate,
    List<int>? CategoryIDs
);
