using FluentValidation;

namespace SulyEcom.Application.Validators.Base.Slugs
{
    public static class BaseSlugValidatorExt
    {
        public static IRuleBuilderOptions<T, string> ValidatorSlug<T>(this IRuleBuilder<T, string> RuleBuilder, int MaxLength)
        {
            return RuleBuilder
                .NotEmpty().WithMessage("Slug alanı zorunludur.")
                .MaximumLength(MaxLength).WithMessage($"Slug alanı maksimum {MaxLength} karakter olabilir.")
                .Matches("^[a-z0-9]+(-[a-z0-9]+)*$").WithMessage("Slug alanı sadece küçük harf, rakam ve tire içerebilir (Örn: erkek-parfumleri)");
        }
    }
}
