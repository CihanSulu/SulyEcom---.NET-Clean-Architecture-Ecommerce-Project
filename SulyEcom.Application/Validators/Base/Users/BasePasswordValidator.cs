using FluentValidation;
using System.Linq.Expressions;

namespace SulyEcom.Application.Validators.Base.Users
{
    public static class BasePasswordValidator
    {
        public static IRuleBuilderOptions<T, string> ValidatorPassword<T>(this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty().WithMessage("Şifre alanı zorunludur.")
                .MinimumLength(8).WithMessage("Şifre alanı minimum 8 karakter olmalı")
                .MaximumLength(50).WithMessage("Şifre en fazla 50 karakter olabilir.");
        }

        public static IRuleBuilderOptions<T, string> ValidatorPasswordConfirm<T>(this IRuleBuilder<T, string> ruleBuilder,Expression<Func<T, string>> passwordExpression)
        {
            return ruleBuilder
                .NotEmpty().WithMessage("Şifre tekrar alanı zorunludur.")
                .Equal(passwordExpression).WithMessage("Şifreler birbiriyle eşleşmiyor.");
        }
    }
}
