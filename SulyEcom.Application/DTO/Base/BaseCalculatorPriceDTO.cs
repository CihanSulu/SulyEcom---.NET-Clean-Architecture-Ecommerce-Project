using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Domain.Enums.Coupons;

namespace SulyEcom.Application.DTO.Base
{
    public class BaseCalculatorPriceDTO
    {
        public decimal ProductPrice { get; set; }
        public List<ProductDiscountDto>? ProductDiscounts { get; set; }
        public decimal ProductDiscountPrice
        {
            get
            {
                decimal finalPrice = ProductPrice;
                if (ProductDiscounts == null || !ProductDiscounts.Any())
                {
                    return finalPrice;
                }

                foreach (var discount in ProductDiscounts.OrderByDescending(_ => _.ProductDiscountID))
                {
                    if (discount.ProductDiscountType == DiscountTypeEnum.Fixed)
                    {
                        finalPrice -= discount.ProductDiscountValue;
                    }
                    else if (discount.ProductDiscountType == DiscountTypeEnum.Percentage)
                    {
                        finalPrice -= (finalPrice * discount.ProductDiscountValue / 100);
                    }
                }

                // Para 2 haneye yuvarlanır: listede gösterilen fiyat ile siparişte hesaplanan fiyat birebir aynı olsun
                return finalPrice < 0 ? 0 : Math.Round(finalPrice, 2, MidpointRounding.AwayFromZero);
            }
        }
    }
}
