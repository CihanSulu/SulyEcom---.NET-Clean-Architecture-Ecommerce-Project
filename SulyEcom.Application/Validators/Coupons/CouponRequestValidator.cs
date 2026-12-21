using FluentValidation;
using SulyEcom.Application.Models.Coupons;
using SulyEcom.Domain.Enums.Coupons;

namespace SulyEcom.Application.Validators.Coupons
{
    public class CouponRequestValidator : AbstractValidator<CouponRequest>
    {
        public CouponRequestValidator()
        {
            RuleFor(_ => _.CouponCode)
                .NotEmpty().WithMessage("Kupon kodu alanı zorunludur.")
                .MaximumLength(50).WithMessage("Kupon kodu maksimum 50 karakter olabilir.")
                .Matches("^[a-zA-Z0-9_-]+$").WithMessage("Kupon kodu sadece harf, rakam, tire ve alt çizgi içerebilir.");

            RuleFor(_ => _.CouponDescription)
                .MaximumLength(500).WithMessage("Kupon açıklama alanı maksimum 500 karakter olabilir.");

            RuleFor(_ => _.CouponType)
                .NotEmpty().WithMessage("Kupon tipi alanı zorunludur.")
                .IsInEnum().WithMessage("Geçersiz kupon tipi.");

            RuleFor(_ => _.CouponValue)
                .GreaterThan(0m).WithMessage("Kupon değeri 0'dan büyük olmalıdır.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true).WithMessage("Kupon değeri en fazla 16 tam ve 2 ondalık basamak içerebilir.");

            RuleFor(_ => _.CouponValue)
                .LessThanOrEqualTo(100m).WithMessage("Yüzde kupon değeri 100'den büyük olamaz.")
                .When(_ => _.CouponType == DiscountTypeEnum.Percentage);

            RuleFor(_ => _.CouponMinimumCartTotal)
                .GreaterThan(0m).WithMessage("Minimum sepet tutarı 0'dan büyük olmalıdır.")
                .When(_ => _.CouponMinimumCartTotal.HasValue);

            RuleFor(_ => _.CouponUserLimit)
                .GreaterThan(0).WithMessage("Kişi başı kullanım limiti 0'dan büyük olmalıdır.")
                .When(_ => _.CouponUserLimit.HasValue);

            RuleFor(_ => _.CouponTotalUsageLimit)
                .GreaterThan(0).WithMessage("Toplam kullanım limiti 0'dan büyük olmalıdır.")
                .When(_ => _.CouponTotalUsageLimit.HasValue);

            RuleFor(_ => _.CouponEndDate)
                .GreaterThan(_ => _.CouponStartDate).WithMessage("Kupon bitiş tarihi başlangıç tarihinden sonra olmalıdır.")
                .When(_ => _.CouponStartDate.HasValue && _.CouponEndDate.HasValue);
        }
    }
}
