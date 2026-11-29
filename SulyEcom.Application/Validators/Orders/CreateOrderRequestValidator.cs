using FluentValidation;
using SulyEcom.Application.Models.Orders;
using SulyEcom.Application.Validators.Base.Address;
using SulyEcom.Application.Validators.Base.Users;
using SulyEcom.Domain.Enums.Order;

namespace SulyEcom.Application.Validators.Orders
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        private static readonly string[] AllowedDevices = ["Pc", "Mobil", "Tablet"];
        public CreateOrderRequestValidator()
        {
            RuleFor(_ => _.OrderCartTotal)
                .NotEmpty().WithMessage("Sepet tutarı alanı boş veya geçersiz olamaz.")
                .GreaterThan(0m).WithMessage("Sepet tutarı 0'dan büyük olmalıdır.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true)
                    .WithMessage("Sepet tutarı en fazla 16 tam ve 2 ondalık basamak içerebilir.")
                .LessThanOrEqualTo(9999999999999999.99m)
                    .WithMessage("Sepet tutarı tanımlanan boyut limitini aşıyor.");

            RuleFor(_ => _.OrderPaymentType)
                .NotEmpty().WithMessage("Ödeme tipi alanı boş olamaz.")
                .IsInEnum().WithMessage("Geçersiz ödeme tipi.");

            RuleFor(_ => _.OrderItems)
             .NotEmpty().WithMessage("Sipariş detay boş veya geçersiz olamaz");

            RuleForEach(_ => _.OrderItems)
                .SetValidator(new CreateOrderItemRequestValidator());

            RuleFor(_ => _.OrderUserAddressID)
                .GreaterThan(0).WithMessage("Geçerli bir kullanıcı adresi seçilmelidir.")
                .When(_ => _.OrderUserAddressID.HasValue);

            RuleFor(_ => _.OrderNote)
                .MaximumLength(500).WithMessage("Sipariş notu alanı maksimum 500 karakter olabilir.")
                .When(_ => !string.IsNullOrWhiteSpace(_.OrderNote));

            RuleFor(_ => _.OrderDevice)
                .NotEmpty().WithMessage("Sipariş verilen cihaz bilgisi alanı boş olamaz")
                .MaximumLength(100).WithMessage("Sipariş verilen cihaz bilgisi alanı maksimum 100 karakter olabilir.")
                .Must(device => AllowedDevices.Contains(device)).WithMessage("Geçersiz cihaz bilgisi. Sadece [Pc, Telefon, Tablet] değerleri girilebilir.");

            RuleFor(_ => _.OrderCouponCode)
                .MaximumLength(50).WithMessage("Kupon kodu maksimum 50 karakter olabilir.")
                .When(_ => !string.IsNullOrWhiteSpace(_.OrderCouponCode));

            RuleFor(_ => _.ReceiverName).ValidatorReceiverName();
            RuleFor(_ => _.ReceiverSurname).ValidatorReceiverSurname();
            RuleFor(_ => _.ReceiverEmailAddress).ValidatorEmail();
            RuleFor(_ => _.ReceiverPhone).NotEmpty().WithMessage("Alıcı telefon numarası alanı zorunludur.").ValidatorReceiverPhone();
            RuleFor(_ => _.ReceiverCityID).ValidatorReceiverCity();
            RuleFor(_ => _.ReceiverDistrictID).ValidatorReceiverDistrict();
            RuleFor(_ => _.ReceiverFullAddress).ValidatorReceiverFullAdress();
        }
    }
}
