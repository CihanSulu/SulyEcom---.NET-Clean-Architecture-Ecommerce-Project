using AutoMapper;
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
            var SlidersDto = _Mapper.Map<List<SliderDTO>>(Sliders);
            var CacheOptions = new MemoryCacheEntryOptions().SetSliderCachePolicy();
            _Cache.Create(CacheKey, SlidersDto, CacheOptions, CacheTags.Sliders);

            
            return BaseResult<List<SliderDTO>>.Success(SlidersDto);
        }

        public async Task<IBaseResult> CreateSliderAsync(CreateSliderRequest Request,CancellationToken cancellationToken)
        {
            try
            {
                var file = new FileUploadItem()
                {
                    FileName = Request.SliderFile.FileName,
                    FileStream = Request.SliderFile.OpenReadStream(),
                };

                var path = await _FileService.UploadAsync(file, "sliders", cancellationToken);
                var Slider = new Slider()
                {
                    SliderTitle = Request.SliderTitle,
                    SliderDescription = Request.SliderDescription,
                    SliderUrl = path,
                    SliderRanking = 
                };

                await _SliderRepository.AddAsync(Slider);
                await _UnitOfWork.CommitAsync();
                return BaseResult.Success("Slider başarıyla eklendi");
            }
            catch
            {
                throw;
            }
            finally
            {
                foreach (var file in files)
                    await file.FileStream.DisposeAsync();
            }
        }
    }
}
