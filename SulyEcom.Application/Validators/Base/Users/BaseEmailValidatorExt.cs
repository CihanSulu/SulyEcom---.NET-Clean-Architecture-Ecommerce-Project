using FluentValidation;

namespace SulyEcom.Application.Validators.Base.Users
{
    public static class BaseEmailValidatorExt
    {
        public static IRuleBuilderOptions<T,string> ValidatorEmail<T>(this IRuleBuilder<T, string> RuleBuilder)
        {
            return RuleBuilder
                .NotEmpty().WithMessage("E-posta adresi alanı zorunludur")
                .MaximumLength(100).WithMessage("Email alanı maksimum 100 karakter olabilir")
                .EmailAddress().WithMessage("Hatalı e-mail adres formatı");
        }
    }
}
