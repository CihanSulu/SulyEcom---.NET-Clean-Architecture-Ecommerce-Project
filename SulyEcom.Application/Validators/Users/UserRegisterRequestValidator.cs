using FluentValidation;
using SulyEcom.Application.Models.User;
using SulyEcom.Application.Validators.Base.Users;

namespace SulyEcom.Application.Validators.Users
{
    public class UserRegisterRequestValidator : AbstractValidator<UserRegisterRequest>
    {
        public UserRegisterRequestValidator()
        {
            RuleFor(_ => _.UserFullName)
                .NotEmpty().WithMessage("İsim alanı zorunludur.")
                .MinimumLength(2).WithMessage("İsim alanı minimum 2 karakter olabilir.")
                .MaximumLength(50).WithMessage("İsim alanı maksimum 50 karakter olabilir.");

            RuleFor(_ => _.UserSurname)
                .NotEmpty().WithMessage("Soyişim alanı zorunludur.")
                .MinimumLength(2).WithMessage("Soyisim alanı minimum 3 karakter olabilir.")
                .MaximumLength(50).WithMessage("Soyisim alanı maksimum 50 karakter olabilir.");

            RuleFor(_ => _.UserEmail).ValidatorEmail();

            RuleFor(x => x.UserPhoneNumber)
                .MaximumLength(15).WithMessage("Telefon numarası en fazla 15 karakter olmalıdır.")
                .Matches(@"^(\+90|0)?5\d{9}$")
                .WithMessage("Geçerli bir telefon numarası giriniz (Örn: 05554443322)")
                .When(x => !string.IsNullOrEmpty(x.UserPhoneNumber));

            RuleFor(x => x.UserPassword).ValidatorPassword();
            RuleFor(x => x.UserPasswordReply).ValidatorPasswordConfirm(_ => _.UserPassword);
        }
    }
}
