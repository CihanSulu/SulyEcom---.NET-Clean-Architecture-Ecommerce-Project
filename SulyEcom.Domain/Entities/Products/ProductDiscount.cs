using SulyEcom.Domain.Enums.Coupons;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Products
{
    public class ProductDiscount : IBaseEntity
    {
        public int ProductDiscountID { get; set; }
        public Product? Product { get; set; }
        public int ProductDiscountProductID { get; set; }
        public DiscountTypeEnum ProductDiscountType { get; set; } //İndirim tipi yüzde veya sabit değer
        public decimal ProductDiscountValue { get; set; } //indirilecek tutar value 
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
