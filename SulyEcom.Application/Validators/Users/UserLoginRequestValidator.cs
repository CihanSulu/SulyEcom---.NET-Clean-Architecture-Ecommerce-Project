using FluentValidation;
using SulyEcom.Application.Models.User;
using SulyEcom.Application.Validators.Base.Users;

namespace SulyEcom.Application.Validators.Users
{
    public class UserLoginRequestValidator : AbstractValidator<UserLoginRequest>
    {
        public UserLoginRequestValidator()
        {
            RuleFor(_ => _.EmailAdress).ValidatorEmail();
            RuleFor(_ => _.Password).ValidatorPassword();
        }
    }
}
