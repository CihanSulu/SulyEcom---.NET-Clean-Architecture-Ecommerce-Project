using FluentValidation;
using SulyEcom.Application.Models.SiteConfigs;
using SulyEcom.Application.Validators.Base.Address;
using SulyEcom.Application.Validators.Base.Users;

namespace SulyEcom.Application.Validators.SiteConfigs
{
    public class UpdateSiteConfigRequestValidator : AbstractValidator<UpdateSiteConfigRequest>
    {
        public UpdateSiteConfigRequestValidator()
        {
            RuleFor(_ => _.ConfigSiteName)
                .NotEmpty().WithMessage("Site ismi alanı zorunludur")
                .MinimumLength(2).WithMessage("Site ismi alanı minimum 2 karakter olabilir.")
                .MaximumLength(200).WithMessage("Site ismi alanı maksimum 200 karakter olabilir.");

            RuleFor(_ => _.ConfigSiteUrl)
                .NotEmpty().WithMessage("Site url alanı zorunludur")
                .MinimumLength(5).WithMessage("Site url alanı minimum 5 karakter olabilir.")
                .MaximumLength(200).WithMessage("Site url alanı maksimum 200 karakter olabilir.");

            RuleFor(_ => _.ConfigFooterDescription)
                .MinimumLength(50).WithMessage("Site footer yazı minimum 50 karakter olabilir.")
                .MaximumLength(950).WithMessage("Site footer yazı alanı maksimum 950 karakter olabilir.");

            RuleFor(_ => _.ConfigAboutDescription)
                .MinimumLength(100).WithMessage("Hakkımızda alanı minimum 100 karakter olabilir.");

            RuleFor(_ => _.ConfigPhone1).ValidatorReceiverPhone();
            RuleFor(_ => _.ConfigPhone2).ValidatorReceiverPhone();

            RuleFor(_ => _.ConfigEmail)
                .MaximumLength(100).WithMessage("Email alanı maksimum 100 karakter olabilir")
                .EmailAddress().WithMessage("Hatalı e-mail adres formatı");

            RuleFor(_ => _.ConfigAddress1)
                .MinimumLength(2).WithMessage("Adres1 alanı minimum 2 karakter olabilir.")
                .MaximumLength(500).WithMessage("Adres1 alanı maksimum 500 karakter olabilir.");

            RuleFor(_ => _.ConfigAddress2)
                .MinimumLength(2).WithMessage("Adres1 alanı minimum 2 karakter olabilir.")
                .MaximumLength(500).WithMessage("Adres1 alanı maksimum 500 karakter olabilir.");

            RuleFor(_ => _.ConfigWhatsappNo).ValidatorReceiverPhone();

            RuleFor(_ => _.ConfigFacebookUrl).MaximumLength(500).WithMessage("Facebook url alanı maksimum 500 karakter olabilir.");
            RuleFor(_ => _.ConfigInstagramUrl).MaximumLength(500).WithMessage("Instagram url alanı maksimum 500 karakter olabilir.");
            RuleFor(_ => _.ConfigXUrl).MaximumLength(500).WithMessage("X url alanı maksimum 500 karakter olabilir.");
            RuleFor(_ => _.ConfigYoutubeUrl).MaximumLength(500).WithMessage("Youtube url alanı maksimum 500 karakter olabilir.");
            RuleFor(_ => _.ConfigeTelegramUrl).MaximumLength(500).WithMessage("Telegram url alanı maksimum 500 karakter olabilir.");

        }
    }
}
