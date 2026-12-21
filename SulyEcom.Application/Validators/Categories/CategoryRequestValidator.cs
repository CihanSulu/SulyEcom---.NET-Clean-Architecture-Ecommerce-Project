using FluentValidation;
using SulyEcom.Application.Models.Categories;
using SulyEcom.Application.Validators.Base.Slugs;

namespace SulyEcom.Application.Validators.Categories
{
    public class CategoryRequestValidator : AbstractValidator<CategoryRequest>
    {
        public CategoryRequestValidator()
        {
            RuleFor(_ => _.CategoryName)
                .NotEmpty().WithMessage("Kategori adı alanı zorunludur.")
                .MinimumLength(2).WithMessage("Kategori adı alanı minimum 2 karakter olmalı.")
                .MaximumLength(100).WithMessage("Kategori adı alanı maksimum 100 karakter olabilir.");

            RuleFor(_ => _.CategorySlug).ValidatorSlug(150);

            RuleFor(_ => _.CategoryParentID)
                .GreaterThan(0).WithMessage("Geçerli bir üst kategori seçilmelidir.")
                .When(_ => _.CategoryParentID.HasValue);

            RuleFor(_ => _.CoverFile)
                .Must(file => file!.Length > 0).WithMessage("Kategori görseli içeriği boş olamaz.")
                .When(_ => _.CoverFile is not null);
        }
    }
}
