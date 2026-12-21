using FluentValidation;
using SulyEcom.Application.Models.Sliders;

namespace SulyEcom.Application.Validators.Sliders
{
    public class UpdateSliderRankingRequestValidator : AbstractValidator<UpdateSliderRankingRequest>
    {
        public UpdateSliderRankingRequestValidator()
        {
            RuleFor(_ => _.SliderIDs)
                .NotEmpty().WithMessage("Sıralama listesi alanı zorunludur.");
        }
    }
}
