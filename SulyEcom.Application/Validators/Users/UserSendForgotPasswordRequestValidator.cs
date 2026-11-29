using FluentValidation;
using SulyEcom.Application.Models.User;
using SulyEcom.Application.Validators.Base.Users;

namespace SulyEcom.Application.Validators.Users
{
    public class UserSendForgotPasswordRequestValidator : AbstractValidator<UserSendForgotPasswordRequest>
    {
        public UserSendForgotPasswordRequestValidator()
        {
            RuleFor(_ => _.UserEmail).ValidatorEmail();
        }
    }
}
