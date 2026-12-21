using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.Sliders;

namespace SulyEcom.Application.Interfaces.Features.Guest.Sliders
{
    public interface ISliderService
    {
        Task<IBaseResult> GetSliders();
        Task<IBaseResult> CreateSliderAsync(CreateSliderRequest Request, CancellationToken cancellationToken);
        Task<IBaseResult> UpdateSliderAsync(UpdateSliderRequest Request, int Id, CancellationToken cancellationToken);
        Task<IBaseResult> UpdateSliderRankingAsync(UpdateSliderRankingRequest Request);
        Task<IBaseResult> DeleteSliderAsync(int Id);
    }
}
