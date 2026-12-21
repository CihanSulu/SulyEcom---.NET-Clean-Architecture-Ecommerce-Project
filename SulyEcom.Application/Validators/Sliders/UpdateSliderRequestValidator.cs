using FluentValidation;
using SulyEcom.Application.Models.Sliders;

namespace SulyEcom.Application.Validators.Sliders
{
    public class UpdateSliderRequestValidator : AbstractValidator<UpdateSliderRequest>
    {
        public UpdateSliderRequestValidator()
        {
            RuleFor(_ => _.SliderTitle)
                .MaximumLength(200).WithMessage("Slider başlık alanı maksimum 200 karakter olabilir.");

            RuleFor(_ => _.SliderDescription)
                .MaximumLength(500).WithMessage("Slider açıklama alanı maksimum 500 karakter olabilir.");

            RuleFor(_ => _.SliderFile)
                .Must(file => file!.Length > 0).WithMessage("Slider içeriği boş olamaz.")
                .When(_ => _.SliderFile is not null);
        }
    }
}
