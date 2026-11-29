using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.Sliders;

namespace SulyEcom.Application.Interfaces.Features.Guest.Sliders
{
    public interface ISliderService
    {
        Task<IBaseResult> GetSliders();
        Task<IBaseResult> CreateSliderAsync(CreateSliderRequest Request, CancellationToken cancellationToken);
    }
}
