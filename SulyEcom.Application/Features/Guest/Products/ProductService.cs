using AutoMapper;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Products;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.Products;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.Products;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Products
{
    public class ProductService(IProductRepository _ProductRepository, IProductCommentRepository _ProductCommentRepository, IMapper _Mapper, IUnitOfWork _UnitOfWork, IMemoryCacheService _Cache) : IProductService
    {
        public async Task<IBaseResult> GetProductsAsync(PaginationParams Query)
        {
            var CacheKey = $"products:p-{Query.Page}-ps-{Query.PageSize}-o-{Query.OrderBy}-f-{Query.Filter}";
            if (_Cache.TryGetValue(CacheKey, out PagedResult<ProductListDto>? CachedProducts) && CachedProducts is not null)
                return BaseResult<PagedResult<ProductListDto>>.Success(CachedProducts);

            var Products = await _ProductRepository.GetProductsAsync(Query);
            PagedResult<ProductListDto> ProductsDto = new PagedResult<ProductListDto>()
            {
                Page = Products!.Page,
                PageSize = Products.PageSize,   
                TotalItems = Products.TotalItems,
            };
            ProductsDto.Items = _Mapper.Map<List<ProductListDto>>(Products?.Items);

            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, ProductsDto, CacheOptions, CacheTags.Products);
            return BaseResult<PagedResult<ProductListDto>>.Success(ProductsDto);
        }

        public async Task<IBaseResult> GetProductDetailAsync(int Id)
        {
            var CacheKey = $"product:id-{Id}";
            if (_Cache.TryGetValue(CacheKey, out ProductDto? CachedProduct) && CachedProduct is not null)
                return BaseResult<ProductDto>.Success(CachedProduct);

            var Product = await _ProductRepository.GetByIdAsync(Id);
            if (Product is null) return BaseResult.Fail("Not Found", HttpStatusCode.NotFound);

            var ProductDto = _Mapper.Map<ProductDto>(Product);
            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, ProductDto, CacheOptions, CacheTags.Products);

            return BaseResult<ProductDto>.Success(ProductDto);
        }

        public async Task<IBaseResult> GetProductCommentsAsync(PaginationParams Query, int Id)
        {
            var CacheKey = $"product-comments:id-{Id}-p-{Query.Page}-ps-{Query.PageSize}-o-{Query.OrderBy}-f-{Query.Filter}";
            if (_Cache.TryGetValue(CacheKey, out PagedResult<ProductCommentDto>? CachedProductComments) && CachedProductComments is not null)
                return BaseResult<PagedResult<ProductCommentDto>>.Success(CachedProductComments);

            if(!await _ProductRepository.AnyAsync(_ =>_.ProductID == Id)) return BaseResult.Fail("Not Found", HttpStatusCode.NotFound);

            var Comments = await _ProductCommentRepository.GetAllAsync(Query,_ => _.CommentProductID == Id);
            PagedResult<ProductCommentDto> CommentsDto = new PagedResult<ProductCommentDto>()
            {
                Page = Comments!.Page,
                PageSize = Comments.PageSize,
                TotalItems = Comments.TotalItems,
            };
            CommentsDto.Items = _Mapper.Map<List<ProductCommentDto>>(Comments?.Items);

            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, CommentsDto, CacheOptions, CacheTags.Products);         
            return BaseResult<PagedResult<ProductCommentDto>>.Success(CommentsDto);
        }

        public async Task<IBaseResult> CreateComment(ProductCommentRequest Request, int Id)
        {
            if(!await _ProductRepository.AnyAsync(_ => _.ProductID == Id)) return BaseResult.Fail("Not Found", HttpStatusCode.NotFound);
            var NewComment = _Mapper.Map<ProductComment>(Request);
            NewComment.CommentProductID = Id;
            await _ProductCommentRepository.AddAsync(NewComment);
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success("Yorumunuz başarıyla onaya gönderildi");
        }
    }
}
