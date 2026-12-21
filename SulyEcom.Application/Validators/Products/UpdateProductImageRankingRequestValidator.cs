using FluentValidation;
using SulyEcom.Application.Models.Products;

namespace SulyEcom.Application.Validators.Products
{
    public class UpdateProductImageRankingRequestValidator : AbstractValidator<UpdateProductImageRankingRequest>
    {
        public UpdateProductImageRankingRequestValidator()
        {
            RuleFor(_ => _.ImageIDs)
                .NotEmpty().WithMessage("Sıralama listesi alanı zorunludur.");
        }
    }
}
