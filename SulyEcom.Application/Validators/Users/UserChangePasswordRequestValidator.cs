using FluentValidation;
using SulyEcom.Application.Models.User;
using SulyEcom.Application.Validators.Base.Users;

namespace SulyEcom.Application.Validators.Users
{
    public class UserChangePasswordRequestValidator : AbstractValidator<UserChangePasswordRequest>
    {
        public UserChangePasswordRequestValidator()
        {
            RuleFor(_ => _.UserCurrentPassword).NotEmpty().WithMessage("Mevcut şifre alanı zorunludur.");
            RuleFor(_ => _.UserPassword).ValidatorPassword();
            RuleFor(_ => _.UserPasswordReply).ValidatorPasswordConfirm(_ => _.UserPassword);
        }
    }
}
