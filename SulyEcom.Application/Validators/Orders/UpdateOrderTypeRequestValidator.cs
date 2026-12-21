using FluentValidation;
using SulyEcom.Application.Models.Orders;

namespace SulyEcom.Application.Validators.Orders
{
    public class UpdateOrderTypeRequestValidator : AbstractValidator<UpdateOrderTypeRequest>
    {
        public UpdateOrderTypeRequestValidator()
        {
            RuleFor(_ => _.OrderType)
                .NotEmpty().WithMessage("Sipariş durumu alanı zorunludur.")
                .IsInEnum().WithMessage("Geçersiz sipariş durumu.");
        }
    }
}
