using FluentValidation;
using SulyEcom.Application.Models.User;

namespace SulyEcom.Application.Validators.Users
{
    public class UserLoginWithRefreshTokenRequestValidator : AbstractValidator<UserLoginWithRefreshTokenRequest>
    {
        public UserLoginWithRefreshTokenRequestValidator()
        {
            RuleFor(_ => _.RefreshToken)
                .NotEmpty().WithMessage("Refresh token alanı zorunludur.")
                .MaximumLength(50).WithMessage("Refresh token alanı maksimum 50 karakter olabilir");
        }
    }
}
