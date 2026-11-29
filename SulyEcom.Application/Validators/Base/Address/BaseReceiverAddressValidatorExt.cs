using FluentValidation;

namespace SulyEcom.Application.Validators.Base.Address
{
    public static class BaseReceiverAddressValidatorExt
    {
        public static IRuleBuilderOptions<T, string> ValidatorReceiverName<T>(this IRuleBuilder<T, string> RuleBuilder)
        {
            return RuleBuilder
                .NotEmpty().WithMessage("Alıcı adı alanı zorunludur.")
                .MinimumLength(2).WithMessage("Alıcı adı minimum 2 karakter olmalı.")
                .MaximumLength(30).WithMessage("Alıcı adı maksimum 30 karakter olabilir.");
        }
        public static IRuleBuilderOptions<T, string> ValidatorReceiverSurname<T>(this IRuleBuilder<T, string> RuleBuilder)
        {
            return RuleBuilder
                .NotEmpty().WithMessage("Alıcı soyadı alanı zorunludur.")
                .MinimumLength(2).WithMessage("Alıcı soyadı minimum 2 karakter olmalı.")
                .MaximumLength(30).WithMessage("Alıcı soyadı maksimum 30 karakter olabilir.");
        }
        public static IRuleBuilderOptions<T, string?> ValidatorReceiverPhone<T>(this IRuleBuilder<T, string?> RuleBuilder)
        {
            return RuleBuilder
                .MaximumLength(15).WithMessage("Telefon numarası en fazla 15 karakter olmalıdır.")
                .Matches(@"^(\+90|0)?5\d{9}$")
                .WithMessage("Geçerli bir telefon numarası giriniz (Örn: 05554443322)")
                .When(x => !string.IsNullOrWhiteSpace(
                    ""
                ));
        }
        public static IRuleBuilderOptions<T, int> ValidatorReceiverCity<T>(this IRuleBuilder<T, int> RuleBuilder)
        {
            return RuleBuilder
                .NotEmpty().WithMessage("Alıcı şehir bilgisi alanı zorunludur.")
                .GreaterThan(0).WithMessage("Geçersiz il kodu.")
                .InclusiveBetween(1, 81).WithMessage("Alıcı şehir bilgisi 1 ile 81 arasında olmalıdır.");
        }
        public static IRuleBuilderOptions<T, int> ValidatorReceiverDistrict<T>(this IRuleBuilder<T, int> RuleBuilder)
        {
            return RuleBuilder
                .NotEmpty().WithMessage("Alıcı ilçe bilgisi alanı zorunludur.")
                .GreaterThan(0).WithMessage("Geçersiz ilçe kodu.");
        }
        public static IRuleBuilderOptions<T, string> ValidatorReceiverFullAdress<T>(this IRuleBuilder<T, string> RuleBuilder)
        {
            return RuleBuilder
                .NotEmpty().WithMessage("Alıcı adres alanı zorunludur.")
                .MinimumLength(10).WithMessage("Alıcı adres alanı minimum 10 karakter olmalı.")
                .MaximumLength(500).WithMessage("Alıcı adres alanı maksimum 500 karakter olabilir.");
        }

    }
}
