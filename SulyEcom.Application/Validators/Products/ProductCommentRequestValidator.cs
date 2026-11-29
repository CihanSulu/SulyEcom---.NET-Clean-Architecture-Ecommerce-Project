using FluentValidation;
using SulyEcom.Application.Models.Products;

namespace SulyEcom.Application.Validators.Products
{
    public class ProductCommentRequestValidator : AbstractValidator<ProductCommentRequest>
    {
        public ProductCommentRequestValidator()
        {
            RuleFor(_ => _.CommentName)
                .NotEmpty().WithMessage("İsim alanı zorunludur.")
                .MinimumLength(2).WithMessage("İsim alanı minimum 2 karakter olmalıdır.")
                .MaximumLength(30).WithMessage("İsim alanı maksimum 30 karakter olmalıdır.");


            RuleFor(_ => _.CommentSurname)
                .NotEmpty().WithMessage("Soyisim alanı zorunludur.")
                .MinimumLength(2).WithMessage("Soyisim alanı minimum 2 karakter olmalıdır.")
                .MaximumLength(30).WithMessage("Soyisim alanı maksimum 30 karakter olmalıdır.");


            RuleFor(_ => _.CommentStar)
                .NotEmpty().WithMessage("Yorum yıldızı alanı zorunludur.")
                .IsInEnum().WithMessage("Geçersiz yorum yıldızı");

            RuleFor(_ => _.CommentContent)
                .NotEmpty().WithMessage("Yorum alanı zorunludur.")
                .MinimumLength(10).WithMessage("Yorum alanı minimum 10 karakter olmalıdır.")
                .MaximumLength(999).WithMessage("Yorum alanı maksimum 999 karakter olmalıdır.");
        }
    }
}
