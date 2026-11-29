using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Categories;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Categories;
using SulyEcom.Application.Interfaces.Repositories.Categories;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Domain.Constants;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Categories
{
    public class CategoryService(ICategoryRepository _CategoryRepository, IProductRepository _ProductRepository, IMapper _Mapper, IMemoryCacheService _Cache) : ICategoryService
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
    }
}
