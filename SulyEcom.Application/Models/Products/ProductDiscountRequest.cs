using SulyEcom.Domain.Enums.Coupons;

namespace SulyEcom.Application.Models.Products;
public record ProductDiscountRequest(DiscountTypeEnum ProductDiscountType, decimal ProductDiscountValue);
