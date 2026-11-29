using FluentValidation;
using SulyEcom.Application.Models.User;
using SulyEcom.Application.Validators.Base.Users;

namespace SulyEcom.Application.Validators.Users
{
    public class UserUpdatePasswordRequestValidator : AbstractValidator<UserUpdatePasswordRequest>
    {
        public UserUpdatePasswordRequestValidator()
        {
            RuleFor(x => x.UserPassword).ValidatorPassword();
            RuleFor(x => x.UserPasswordReply).ValidatorPasswordConfirm(_ => _.UserPassword);
        }
    }
}
