using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Slider;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Sliders;
using SulyEcom.Application.Interfaces.Files;
using SulyEcom.Application.Interfaces.Repositories.Sliders;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.Files;
using SulyEcom.Application.Models.Sliders;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.Sliders;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Sliders
{
    public class SliderService(IMemoryCacheService _Cache,IMapper _Mapper, ISliderRepository _SliderRepository, IFileService _FileService, IUnitOfWork _UnitOfWork) : ISliderService
    {
        public async Task<IBaseResult> GetSliders()
        {
            var CacheKey = $"sliders";
            if (_Cache.TryGetValue(CacheKey, out List<SliderDTO>? CachedSliders) && CachedSliders is not null)
                return BaseResult<List<SliderDTO>>.Success(CachedSliders);

            var Sliders = await _SliderRepository.GetAllAsync();
            var SlidersDto = _Mapper.Map<List<SliderDTO>>(Sliders.OrderBy(_ => _.SliderRanking));
            var CacheOptions = new MemoryCacheEntryOptions().SetSliderCachePolicy();
            _Cache.Create(CacheKey, SlidersDto, CacheOptions, CacheTags.Sliders);

            return BaseResult<List<SliderDTO>>.Success(SlidersDto);
        }

        public async Task<IBaseResult> CreateSliderAsync(CreateSliderRequest Request,CancellationToken cancellationToken)
        {
            var path = await UploadFileAsync(Request.SliderFile, cancellationToken);
            var Sliders = await _SliderRepository.GetAllAsync();
            foreach (var slider in Sliders)
            {
                slider.SliderRanking = slider.SliderRanking + 1;
                _SliderRepository.Update(slider);
            }

            var NewSlider = new Slider()
            {
                SliderTitle = Request.SliderTitle,
                SliderDescription = Request.SliderDescription,
                SliderUrl = path,
                SliderRanking = 1
            };

            await _SliderRepository.AddAsync(NewSlider);
            await _UnitOfWork.CommitAsync();
            _Cache.Remove("sliders");
            return BaseResult.Success("Slider başarıyla eklendi");
        }

        public async Task<IBaseResult> UpdateSliderAsync(UpdateSliderRequest Request, int Id, CancellationToken cancellationToken)
        {
            var Slider = await _SliderRepository.GetByIdAsync(Id);
            if (Slider is null) return BaseResult.Fail("Slider bulunamadı.", HttpStatusCode.NotFound);

            var OldPath = Slider.SliderUrl;
            Slider.SliderTitle = Request.SliderTitle;
            Slider.SliderDescription = Request.SliderDescription;
            if (Request.SliderFile is not null)
                Slider.SliderUrl = await UploadFileAsync(Request.SliderFile, cancellationToken);

            await _UnitOfWork.CommitAsync();
            _Cache.Remove("sliders");

            if (Request.SliderFile is not null && !string.IsNullOrWhiteSpace(OldPath))
                await _FileService.DeleteAsync(OldPath, cancellationToken);

            return BaseResult.Success("Slider başarıyla güncellendi");
        }

        public async Task<IBaseResult> UpdateSliderRankingAsync(UpdateSliderRankingRequest Request)
        {
            var Sliders = await _SliderRepository.GetAllAsync();
            if (Request.SliderIDs.Count != Sliders.Count || Sliders.Any(_ => !Request.SliderIDs.Contains(_.SliderID)))
                return BaseResult.Fail("Sıralama listesi tüm sliderları birer kez içermelidir.", HttpStatusCode.BadRequest);

            foreach (var slider in Sliders)
            {
                slider.SliderRanking = Request.SliderIDs.IndexOf(slider.SliderID) + 1;
                _SliderRepository.Update(slider);
            }

            await _UnitOfWork.CommitAsync();
            _Cache.Remove("sliders");
            return BaseResult.Success("Slider sıralaması başarıyla güncellendi");
        }

        public async Task<IBaseResult> DeleteSliderAsync(int Id)
        {
            var Slider = await _SliderRepository.GetByIdAsync(Id);
            if (Slider is null) return BaseResult.Fail("Slider bulunamadı.", HttpStatusCode.NotFound);

            var Sliders = await _SliderRepository.GetAllAsync(_ => _.SliderRanking > Slider.SliderRanking);
            foreach (var slider in Sliders)
            {
                slider.SliderRanking = slider.SliderRanking - 1;
                _SliderRepository.Update(slider);
            }

            _SliderRepository.Delete(Slider);
            await _UnitOfWork.CommitAsync();
            _Cache.Remove("sliders");
            return BaseResult.Success("Slider başarıyla silindi");
        }

        private async Task<string> UploadFileAsync(IFormFile File, CancellationToken cancellationToken)
        {
            await using var Stream = File.OpenReadStream();
            return await _FileService.UploadAsync(new FileUploadItem { FileName = File.FileName, FileStream = Stream }, "sliders", cancellationToken);
        }
    }
}
