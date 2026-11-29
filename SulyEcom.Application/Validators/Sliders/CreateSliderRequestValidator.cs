using FluentValidation;
using SulyEcom.Application.Models.Sliders;

namespace SulyEcom.Application.Validators.Sliders
{
    public class CreateSliderRequestValidator : AbstractValidator<CreateSliderRequest>
    {
        public CreateSliderRequestValidator()
        {
            RuleFor(_ => _.SliderTitle)
                .MaximumLength(200).WithMessage("Slider başlık alanı maksimum 200 karakter olabilir.");

            RuleFor(_ => _.SliderDescription)
                .MaximumLength(500).WithMessage("Slider açıklama alanı maksimum 500 karakter olabilir.");

            RuleFor(_ => _.SliderFile)
                .NotEmpty().WithMessage("Slider görseli boş bırakılamaz.")
                .Must(file => file is not null && file.Length > 0).WithMessage("Slider içeriği boş olamaz.");
        }
    }
}
