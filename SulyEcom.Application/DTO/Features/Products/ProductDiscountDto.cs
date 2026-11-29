using SulyEcom.Domain.Enums.Coupons;

namespace SulyEcom.Application.DTO.Features.Products
{
    public class ProductDiscountDto
    {
        public DiscountTypeEnum ProductDiscountType { get; set; } //İndirim tipi yüzde veya sabit değer
        public decimal ProductDiscountValue { get; set; } //indirilecek tutar value 
    }
}
