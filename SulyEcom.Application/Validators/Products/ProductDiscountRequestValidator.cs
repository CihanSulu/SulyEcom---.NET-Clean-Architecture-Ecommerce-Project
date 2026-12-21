using FluentValidation;
using SulyEcom.Application.Models.Products;
using SulyEcom.Domain.Enums.Coupons;

namespace SulyEcom.Application.Validators.Products
{
    public class ProductDiscountRequestValidator : AbstractValidator<ProductDiscountRequest>
    {
        public ProductDiscountRequestValidator()
        {
            RuleFor(_ => _.ProductDiscountType)
                .NotEmpty().WithMessage("İndirim tipi alanı zorunludur.")
                .IsInEnum().WithMessage("Geçersiz indirim tipi.");

            RuleFor(_ => _.ProductDiscountValue)
                .GreaterThan(0m).WithMessage("İndirim değeri 0'dan büyük olmalıdır.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true).WithMessage("İndirim değeri en fazla 16 tam ve 2 ondalık basamak içerebilir.");

            RuleFor(_ => _.ProductDiscountValue)
                .LessThan(100m).WithMessage("Yüzde indirim 100'den küçük olmalıdır.")
                .When(_ => _.ProductDiscountType == DiscountTypeEnum.Percentage);
        }
    }
}
