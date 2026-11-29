using FluentValidation;
using SulyEcom.Application.Models.User;

namespace SulyEcom.Application.Validators.Users
{
    public class UserCartRequestValidator : AbstractValidator<UserCartRequest>
    {
        public UserCartRequestValidator()
        {
            RuleFor(_ => _.CartItems)
                .NotEmpty().WithMessage("Sepet listesi alanı zorunludur.")
                .Must(cart => cart.Count <= 100).WithMessage("Sepet listesi en fazla 100 ürün içerebilir.");
        }
    }
    public class UserCartValidator : AbstractValidator<UserCartItemRequest>
    {
        public UserCartValidator()
        {
            RuleFor(_ => _.ProductQuantity)
                .LessThanOrEqualTo(10000).WithMessage("Tek seferde en fazla 100 adet ürün girebilirsiniz.")
                .GreaterThanOrEqualTo(0).WithMessage("Ürün adeti geçerli bir değer olmalıdır.");
        }
    }
}
