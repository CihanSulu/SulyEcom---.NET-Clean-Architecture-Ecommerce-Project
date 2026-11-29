using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.SiteConfigs;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.SiteConfigs;
using SulyEcom.Application.Interfaces.Files;
using SulyEcom.Application.Interfaces.Repositories.SiteConfigs;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.Files;
using SulyEcom.Application.Models.SiteConfigs;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.SiteConfigs;
using System.Net;
using System.Threading;

namespace SulyEcom.Application.Features.Guest.SiteConfigs
{
    public class SiteConfigService(ISiteConfigRepository _SiteConfigRepository, IMapper _Mapper, IMemoryCacheService _Cache, IFileService _FileService, IUnitOfWork _UnitOfWork) : ISiteConfigService
    {
        public IBaseResult GetConfigs()
        {
            var CacheKey = $"siteconfigs";
            if (_Cache.TryGetValue(CacheKey, out SiteConfigDto? CachedConfigs) && CachedConfigs is not null)
                return BaseResult<SiteConfigDto>.Success(CachedConfigs);

            var Config = _SiteConfigRepository.Where(_ => true);
            if (Config is null) return BaseResult.Fail("Site ayarları bulunamadı.",HttpStatusCode.NotFound);

            var ConfigDto = _Mapper.Map<SiteConfigDto>(Config);
            var CacheOptions = new MemoryCacheEntryOptions().SetSiteConfigCachePolicy();
            _Cache.Create(CacheKey, ConfigDto, CacheOptions, CacheTags.Configs);

            return BaseResult<SiteConfigDto>.Success(ConfigDto);
        }

        public async Task<IBaseResult> DeleteImage(string Type, CancellationToken cancellationToken)
        {
            var Config = _SiteConfigRepository.Where(_ => true);
            if(Config is null) return BaseResult.Fail("Site ayarları bulunamadı.", HttpStatusCode.NotFound);

            if(Type == "Logo1" && !string.IsNullOrWhiteSpace(Config.ConfigSiteLogo1)) 
            {
                await _FileService.DeleteAsync(Config.ConfigSiteLogo1, cancellationToken);
                Config.ConfigSiteLogo1 = null;
                await _UnitOfWork.CommitAsync();
                _Cache.Remove("siteconfigs");
            }
            if (Type == "Logo2" && !string.IsNullOrWhiteSpace(Config.ConfigSiteLogo2))
            {
                await _FileService.DeleteAsync(Config.ConfigSiteLogo2, cancellationToken);
                Config.ConfigSiteLogo2 = null;
                await _UnitOfWork.CommitAsync();
                _Cache.Remove("siteconfigs");
            }
            if (Type == "Favicon" && !string.IsNullOrWhiteSpace(Config.ConfigSiteFavicon))
            {
                await _FileService.DeleteAsync(Config.ConfigSiteFavicon, cancellationToken);
                Config.ConfigSiteFavicon = null;
                await _UnitOfWork.CommitAsync();
                _Cache.Remove("siteconfigs");
            }

            return BaseResult.Success("Site ayarları başarıyla güncellendi");
        }

        public async Task<IBaseResult> UpdateOrCreateConfigAsync(UpdateSiteConfigRequest Request, CancellationToken cancellationToken)
        {
            var Config = _SiteConfigRepository.Where(_ => true);
            var ConfigEntity = Config ?? new SiteConfig();
            _Mapper.Map(Request, ConfigEntity);
            var files = new List<FileUploadItem>();

            try
            {
                if (Request.Logo1File is not null)
                {
                    if (!string.IsNullOrWhiteSpace(ConfigEntity.ConfigSiteLogo1))
                        await _FileService.DeleteAsync(ConfigEntity.ConfigSiteLogo1, cancellationToken);

                    files.Add(new FileUploadItem
                    {
                        FileName = Request.Logo1File.FileName,
                        FileStream = Request.Logo1File.OpenReadStream()
                    });
                }

                if (Request.Logo2File is not null)
                {
                    if (!string.IsNullOrWhiteSpace(ConfigEntity.ConfigSiteLogo2))
                        await _FileService.DeleteAsync(ConfigEntity.ConfigSiteLogo2, cancellationToken);

                    files.Add(new FileUploadItem
                    {
                        FileName = Request.Logo2File.FileName,
                        FileStream = Request.Logo2File.OpenReadStream()
                    });
                }

                if (Request.FaviconFile is not null)
                {
                    if (!string.IsNullOrWhiteSpace(ConfigEntity.ConfigSiteFavicon))
                        await _FileService.DeleteAsync(ConfigEntity.ConfigSiteFavicon, cancellationToken);

                    files.Add(new FileUploadItem
                    {
                        FileName = Request.FaviconFile.FileName,
                        FileStream = Request.FaviconFile.OpenReadStream()
                    });
                }

                if (files.Count > 0)
                {
                    var paths = await _FileService.UploadManyAsync(files,"config",cancellationToken);
                    var pathIndex = 0;

                    if (Request.Logo1File is not null)
                        ConfigEntity.ConfigSiteLogo1 = paths[pathIndex++];

                    if (Request.Logo2File is not null)
                        ConfigEntity.ConfigSiteLogo2 = paths[pathIndex++];

                    if (Request.FaviconFile is not null)
                        ConfigEntity.ConfigSiteFavicon = paths[pathIndex++];
                }

                if (Config is null) await _SiteConfigRepository.AddAsync(ConfigEntity);
                else _SiteConfigRepository.Update(ConfigEntity);
                await _UnitOfWork.CommitAsync();
                _Cache.Remove("siteconfigs");

                return BaseResult.Success("Site ayarları başarıyla güncellendi");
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
