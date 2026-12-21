using FluentValidation;
using SulyEcom.Application.Models.User;
using SulyEcom.Application.Validators.Base.Address;
using SulyEcom.Application.Validators.Base.Users;

namespace SulyEcom.Application.Validators.Users
{
    public class UserAddressRequestValidator : AbstractValidator<UserAddressRequest>
    {
        public UserAddressRequestValidator()
        {
            RuleFor(_ => _.UserAddressTitle)
                .NotEmpty().WithMessage("Adres başlığı alanı zorunludur.")
                .MinimumLength(2).WithMessage("Adres başlığı alanı minimum 2 karakter olmalı.")
                .MaximumLength(50).WithMessage("Adres başlığı alanı maksimum 50 karakter olabilir.");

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
