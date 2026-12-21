using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Categories;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Categories;
using SulyEcom.Application.Interfaces.Files;
using SulyEcom.Application.Interfaces.Repositories.Categories;
using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.Categories;
using SulyEcom.Application.Models.Files;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.Categories;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Categories
{
    public class CategoryService(
        ICategoryRepository _CategoryRepository,
        IProductRepository _ProductRepository,
        ICouponRepository _CouponRepository,
        IFileService _FileService,
        IUnitOfWork _UnitOfWork,
        IMapper _Mapper,
        IMemoryCacheService _Cache
        ) : ICategoryService
    {
        public async Task<IBaseResult> GetCategories()
        {
            var CacheKey = $"categories";
            if (_Cache.TryGetValue(CacheKey, out List<CategoryDto>? CachedCategories) && CachedCategories is not null)
                return BaseResult<List<CategoryDto>>.Success(CachedCategories);

            var Categories = await _CategoryRepository.GetAllCategoriesAsync();
            var CategoriesDto = _Mapper.Map<List<CategoryDto>>(Categories);
            var CacheOptions = new MemoryCacheEntryOptions().SetCategoriesCachePolicy();
            
            _Cache.Create(CacheKey, CategoriesDto, CacheOptions, CacheTags.Categories);
            return BaseResult<List<CategoryDto>>.Success(CategoriesDto);
        }

        public async Task<IBaseResult> GetCategoryDetail(PaginationParams Query, int id)
        {
            var CacheKey = $"category-detail:id-{id}-p-{Query.Page}-ps-{Query.PageSize}-o-{Query.OrderBy}-f-{Query.Filter}";
            if (_Cache.TryGetValue(CacheKey, out CategoryProductDto? CachedCategoryProducts) && CachedCategoryProducts is not null)
                return BaseResult<CategoryProductDto>.Success(CachedCategoryProducts);

            var Category = await _CategoryRepository.GetByIdAsync(id);
            if (Category is null) return BaseResult.Fail("Not Found", HttpStatusCode.NotFound);

            var Products = await _ProductRepository.GetProductsByCategoryAsync(Query, id);

            var CategoryProductsDto = _Mapper.Map<CategoryProductDto>(Category);
            CategoryProductsDto.Products = new PagedResult<ProductListDto>()
            {
                Items = _Mapper.Map<List<ProductListDto>>(Products.Items),
                TotalItems = Products.TotalItems,
                Page = Products.Page,
                PageSize = Products.PageSize
            };

            var CacheOptions = new MemoryCacheEntryOptions().SetCategoriesCachePolicy();
            
            _Cache.Create(CacheKey, CategoryProductsDto, CacheOptions, CacheTags.Categories, CacheTags.Products);
            return BaseResult<CategoryProductDto>.Success(CategoryProductsDto);
        }

        public async Task<IBaseResult> CreateCategoryAsync(CategoryRequest Request, CancellationToken cancellationToken)
        {
            var Error = await CheckCategoryAsync(Request);
            if (Error is not null) return BaseResult.Fail(Error, HttpStatusCode.BadRequest);

            var NewCategory = new Category()
            {
                CategoryName = Request.CategoryName,
                CategorySlug = Request.CategorySlug,
                CategoryParentID = Request.CategoryParentID
            };
            if (Request.CoverFile is not null)
                NewCategory.CategoryCoverImgUrl = await UploadFileAsync(Request.CoverFile, cancellationToken);

            await _CategoryRepository.AddAsync(NewCategory);
            await _UnitOfWork.CommitAsync();
            ClearCache();
            return BaseResult.Success("Kategori başarıyla eklendi");
        }

        public async Task<IBaseResult> UpdateCategoryAsync(CategoryRequest Request, int Id, CancellationToken cancellationToken)
        {
            var Category = await _CategoryRepository.GetByIdAsync(Id);
            if (Category is null) return BaseResult.Fail("Kategori bulunamadı.", HttpStatusCode.NotFound);

            var Error = await CheckCategoryAsync(Request, Id);
            if (Error is not null) return BaseResult.Fail(Error, HttpStatusCode.BadRequest);

            var OldPath = Category.CategoryCoverImgUrl;
            Category.CategoryName = Request.CategoryName;
            Category.CategorySlug = Request.CategorySlug;
            Category.CategoryParentID = Request.CategoryParentID;
            if (Request.CoverFile is not null)
                Category.CategoryCoverImgUrl = await UploadFileAsync(Request.CoverFile, cancellationToken);

            await _UnitOfWork.CommitAsync();
            ClearCache();

            if (Request.CoverFile is not null && !string.IsNullOrWhiteSpace(OldPath))
                await _FileService.DeleteAsync(OldPath, cancellationToken);

            return BaseResult.Success("Kategori başarıyla güncellendi");
        }

        public async Task<IBaseResult> DeleteCategoryAsync(int Id)
        {
            var Category = await _CategoryRepository.GetByIdAsync(Id);
            if (Category is null) return BaseResult.Fail("Kategori bulunamadı.", HttpStatusCode.NotFound);

            if (await _CategoryRepository.AnyAsync(_ => _.CategoryParentID == Id))
                return BaseResult.Fail("Alt kategorisi olan kategori silinemez.", HttpStatusCode.BadRequest);
            if (await _CouponRepository.AnyAsync(_ => _.CouponCategories!.Any(c => c.CouponCategoryCategoryID == Id)))
                return BaseResult.Fail("Kupona bağlı kategori silinemez.", HttpStatusCode.BadRequest);

            _CategoryRepository.Delete(Category);
            await _UnitOfWork.CommitAsync();
            ClearCache();
            return BaseResult.Success("Kategori başarıyla silindi");
        }

        private async Task<string?> CheckCategoryAsync(CategoryRequest Request, int Id = 0)
        {
            if (await _CategoryRepository.AnyAsync(_ => _.CategorySlug == Request.CategorySlug && _.CategoryID != Id))
                return "Bu slug başka bir kategoride kullanılıyor.";

            if (Request.CategoryParentID is null) return null;
            if (Request.CategoryParentID == Id) return "Kategori kendi alt kategorisi olamaz.";

            var Parent = await _CategoryRepository.GetByIdAsync(Request.CategoryParentID.Value);
            if (Parent is null) return "Üst kategori bulunamadı.";
            if (Parent.CategoryParentID is not null) return "Alt kategorinin altına kategori eklenemez.";
            if (await _CategoryRepository.AnyAsync(_ => _.CategoryParentID == Id)) return "Alt kategorisi olan kategori başka bir kategoriye bağlanamaz.";

            return null;
        }

        private async Task<string> UploadFileAsync(IFormFile File, CancellationToken cancellationToken)
        {
            await using var Stream = File.OpenReadStream();
            return await _FileService.UploadAsync(new FileUploadItem { FileName = File.FileName, FileStream = Stream }, "categories", cancellationToken);
        }

        private void ClearCache()
        {
            _Cache.RemoveByTag(CacheTags.Categories);
            _Cache.RemoveByTag(CacheTags.Products);
            _Cache.RemoveByTag(CacheTags.Coupons);
        }
    }
}
