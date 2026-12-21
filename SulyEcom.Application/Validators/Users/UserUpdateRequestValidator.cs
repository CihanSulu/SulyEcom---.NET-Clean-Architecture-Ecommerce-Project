using FluentValidation;
using SulyEcom.Application.Models.User;
using SulyEcom.Application.Validators.Base.Address;

namespace SulyEcom.Application.Validators.Users
{
    public class UserUpdateRequestValidator : AbstractValidator<UserUpdateRequest>
    {
        public UserUpdateRequestValidator()
        {
            RuleFor(_ => _.UserFullName)
                .NotEmpty().WithMessage("İsim alanı zorunludur.")
                .MinimumLength(2).WithMessage("İsim alanı minimum 2 karakter olmalı.")
                .MaximumLength(50).WithMessage("İsim alanı maksimum 50 karakter olabilir.");

            RuleFor(_ => _.UserSurname)
                .NotEmpty().WithMessage("Soyisim alanı zorunludur.")
                .MinimumLength(2).WithMessage("Soyisim alanı minimum 2 karakter olmalı.")
                .MaximumLength(50).WithMessage("Soyisim alanı maksimum 50 karakter olabilir.");

            RuleFor(_ => _.UserPhoneNumber).ValidatorReceiverPhone();
        }
    }
}
