using FluentValidation;
using SulyEcom.Application.Models.Products;
using SulyEcom.Application.Validators.Base.Slugs;

namespace SulyEcom.Application.Validators.Products
{
    public class ProductRequestValidator : AbstractValidator<ProductRequest>
    {
        public ProductRequestValidator()
        {
            RuleFor(_ => _.ProductName)
                .NotEmpty().WithMessage("Ürün adı alanı zorunludur.")
                .MinimumLength(2).WithMessage("Ürün adı alanı minimum 2 karakter olmalı.")
                .MaximumLength(200).WithMessage("Ürün adı alanı maksimum 200 karakter olabilir.");

            RuleFor(_ => _.ProductSlug).ValidatorSlug(250);

            RuleFor(_ => _.ProductPrice)
                .GreaterThan(0m).WithMessage("Ürün fiyatı 0'dan büyük olmalıdır.")
                .PrecisionScale(18, 2, ignoreTrailingZeros: true).WithMessage("Ürün fiyatı en fazla 16 tam ve 2 ondalık basamak içerebilir.");

            RuleFor(_ => _.ProductStock)
                .GreaterThanOrEqualTo(0).WithMessage("Ürün stoğu 0'dan küçük olamaz.");

            RuleFor(_ => _.CategoryIDs)
                .NotEmpty().WithMessage("En az bir kategori seçilmelidir.");
        }
    }
}
