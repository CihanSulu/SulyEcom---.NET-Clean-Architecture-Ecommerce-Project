using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Authorization;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Users;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.Users;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Users
{
    public class UserWishListService(
        IUserWishListRepository _UserWishListRepository,
        IUserAuthorizationService _UserAuthorizationService,
        IProductRepository _ProductRepository,
        IUnitOfWork _UnitOfWork,
        IMapper _Mapper,
        IMemoryCacheService _Cache

        ) : IUserWishListService
    {
        private const string CacheBaseKey = "userWishlist-u-";
        public async Task<IBaseResult> GetWishlist(PaginationParams Query)
        {
            var User = _UserAuthorizationService.GetUser();

            var CacheKey = $"{CacheBaseKey}{User!.UserID}-p-{Query.Page}-ps-{Query.PageSize}-o-{Query.OrderBy}-f-{Query.Filter}";
            if (_Cache.TryGetValue(CacheKey, out UserWishListDto? CachedUserWishList) && CachedUserWishList is not null)
                return BaseResult<UserWishListDto>.Success(CachedUserWishList);

            var pagedProducts = await _UserWishListRepository.GetWishList(Query, User.UserID);
            var mappedItems = _Mapper.Map<List<ProductListDto>>(pagedProducts.Items);
            var pagedProductListDto = new PagedResult<ProductListDto>
            {
                Items = mappedItems,
                TotalItems = pagedProducts.TotalItems,
                Page = pagedProducts.Page,
                PageSize = pagedProducts.PageSize
            };

            var WishlistDto = new UserWishListDto()
            {
                Product = pagedProductListDto
            };

            string userWishlistTag = $"user-wishlist-{User.UserID}";
            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, WishlistDto, CacheOptions, userWishlistTag, CacheTags.Products);

            return BaseResult<UserWishListDto>.Success(WishlistDto);
        }

        public async Task<IBaseResult> RemoveWishList(int ProductID)
        {
            var User = _UserAuthorizationService.GetUser();

            var Product = await _ProductRepository.GetByIdAsync(ProductID);
            if (Product is null) return BaseResult.Fail("Ürün bulunamadı.", HttpStatusCode.NotFound);

            var CacheKey = $"{CacheBaseKey}{User!.UserID}";
            var WishList = _UserWishListRepository.Where(_ => _.WishListProductID == ProductID);
            if (WishList is null) return BaseResult.Fail("Ürün kaldırılamadı. Eklenmemiş ürün.", HttpStatusCode.NotFound);

            _UserWishListRepository.HardDelete(WishList);
            await _UnitOfWork.CommitAsync();

            _Cache.RemoveByTag($"user-wishlist-{User.UserID}");
            return BaseResult.Success("Ürün başarıyla kaldırıldı.");
        }

        public async Task<IBaseResult> AddWishList(int ProductID)
        {
            var User = _UserAuthorizationService.GetUser();

            var Product = await _ProductRepository.GetByIdAsync(ProductID);
            if (Product is null) return BaseResult.Fail("Ürün bulunamadı.", HttpStatusCode.NotFound);

            var CacheKey = $"{CacheBaseKey}{User!.UserID}";
            var WishList = await _UserWishListRepository.AnyAsync(_ => _.WishListProductID == ProductID);
            if (WishList) return BaseResult.Fail("Aynı ürün daha önce eklenmiş.", HttpStatusCode.BadRequest);

            var newWishList = new UserWishList()
            {
                WishListUserID = User.UserID,
                WishListProductID = ProductID
            };

            await _UserWishListRepository.AddAsync(newWishList);
            await _UnitOfWork.CommitAsync();

            _Cache.RemoveByTag($"user-wishlist-{User.UserID}");
            return BaseResult.Success("Ürün başarıyla eklendi.");
        }
    }
}
