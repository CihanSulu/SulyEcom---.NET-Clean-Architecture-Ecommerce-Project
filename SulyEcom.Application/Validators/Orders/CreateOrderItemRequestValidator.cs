using FluentValidation;
using SulyEcom.Application.Models.Orders;

namespace SulyEcom.Application.Validators.Orders
{
    public class CreateOrderItemRequestValidator : AbstractValidator<CreateOrderItemRequest>
    {
        public CreateOrderItemRequestValidator()
        {
            RuleFor(_ => _.OrderItemProductID)
            .NotEmpty().WithMessage("Ürün bilgisi alanı zorunludur.")
            .GreaterThan(0).WithMessage("Geçerli bir ürün seçilmelidir.");

            RuleFor(_ => _.OrderItemPrice)
                .NotEmpty().WithMessage("Ürün birim fiyatı boş veya geçersiz olamaz.")
                .GreaterThan(0m).WithMessage("Ürün birim fiyatı 0'dan büyük olmalıdır.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true)
                    .WithMessage("Ürün birim fiyatı en fazla 16 tam ve 2 ondalık basamak içerebilir.")
                .LessThanOrEqualTo(9999999999999999.99m)
                    .WithMessage("Ürün birim fiyatı veritabanı limitini aşıyor.");

            RuleFor(_ => _.OrderItemQuantity)
                .NotEmpty().WithMessage("Ürün adedi alanı zorunludur.")
                .GreaterThan(0).WithMessage("Ürün adedi en az 1 olmalıdır.")
                .LessThanOrEqualTo(10_000).WithMessage("Ürün adedi izin verilen maksimum sınırı aşıyor.");
        }
    }
}
