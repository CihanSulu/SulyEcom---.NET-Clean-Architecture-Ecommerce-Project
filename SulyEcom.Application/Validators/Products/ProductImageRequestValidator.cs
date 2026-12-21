using FluentValidation;
using SulyEcom.Application.Models.Products;

namespace SulyEcom.Application.Validators.Products
{
    public class ProductImageRequestValidator : AbstractValidator<ProductImageRequest>
    {
        public ProductImageRequestValidator()
        {
            RuleFor(_ => _.ImageFiles)
                .NotEmpty().WithMessage("Ürün görseli boş bırakılamaz.")
                .Must(files => files is null || files.Count <= 10).WithMessage("Tek seferde en fazla 10 görsel yüklenebilir.");

            RuleForEach(_ => _.ImageFiles)
                .Must(file => file.Length > 0).WithMessage("Ürün görseli içeriği boş olamaz.")
                .Must(file => file.Length <= 10 * 1024 * 1024).WithMessage("Ürün görseli maksimum 10 MB olabilir.");
        }
    }
}
