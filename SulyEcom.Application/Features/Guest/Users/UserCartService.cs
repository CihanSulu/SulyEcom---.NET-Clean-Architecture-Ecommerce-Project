using AutoMapper;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Authorization;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Users;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.User;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Entities.Users;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Users
{
    public class UserCartService(
        IUserCartRepository _UserCartRepository, 
        IUserAuthorizationService _UserAuthorizationService,
        IProductRepository _ProductRepository,
        IUnitOfWork _UnitOfWork,
        IMapper _Mapper,
        IMemoryCacheService _Cache
        ) : IUserCartService
    {
        private const string CacheBaseKey = "userCart-u-";
        public async Task<IBaseResult> GetCart()
        {
            var User = _UserAuthorizationService.GetUser();

            var CacheKey = $"{CacheBaseKey}{User!.UserID}";
            if (_Cache.TryGetValue(CacheKey, out List<UserCartDto>? CachedUserCart) && CachedUserCart is not null)
                return BaseResult<List<UserCartDto>>.Success(CachedUserCart);

            var Cart = await _UserCartRepository.GetCart(User.UserID);
            var CartDto = _Mapper.Map<List<UserCartDto>>(Cart);
            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, CartDto, CacheOptions, CacheTags.Products);

            return BaseResult<List<UserCartDto>>.Success(CartDto);
        }

        public async Task<IBaseResult> AddOrUpdateCart(UserCartRequest Request)
        {
            var User = _UserAuthorizationService.GetUser();
            var CacheKey = $"{CacheBaseKey}{User!.UserID}";

            var Items = Request.CartItems.GroupBy(x => x.ProductID).Select(x => x.Last()).ToList();
            List<int> NotFoundProductIDs = new List<int>();
            int AddedCount = 0, UpdatedCount = 0, RemovedCount = 0;

            foreach (var Item in Items)
            {
                var Product = await _ProductRepository.GetByIdAsync(Item.ProductID);
                if (Product is null)
                {
                    NotFoundProductIDs.Add(Item.ProductID);
                    continue;
                }
                else
                {
                    var Cart = _UserCartRepository.Where(_ => _.CartUserID == User!.UserID && _.CartProductID == Product.ProductID);
                    if (Cart is not null)
                    {
                        if (Item.ProductQuantity == 0)
                        {
                            _UserCartRepository.HardDelete(Cart);
                            RemovedCount++;
                        }
                        else
                        {
                            Cart.CartProductQuantity = Item.ProductQuantity;
                            UpdatedCount++;
                        }
                        continue;
                    }

                    if (Item.ProductQuantity > 0)
                    {
                        var CartItem = new UserCart { CartUserID = User!.UserID, CartProductID = Item.ProductID, CartProductQuantity = Item.ProductQuantity };
                        await _UserCartRepository.AddAsync(CartItem);
                        AddedCount++;
                    }
                }
            }

            UserCartResponse UserCartResponse = new UserCartResponse(AddedCount, UpdatedCount, RemovedCount, NotFoundProductIDs);
            if (Items.Count == NotFoundProductIDs.Count) return BaseResult<UserCartResponse>.Fail(UserCartResponse, "Hatalı ürün kodu listesi.", HttpStatusCode.NotFound);


            if (AddedCount > 0 || UpdatedCount > 0 || RemovedCount > 0)
            {
                await _UnitOfWork.CommitAsync();
                _Cache.Remove(CacheKey);
            }
            return BaseResult<UserCartResponse>.Success(UserCartResponse, NotFoundProductIDs.Count > 0 ? "Sepet senkronize edildi. Bazı ürünler bulunamadığı için aktarılamadı." : "Sepet başarıyla senkronize edildi.");
        }

        public async Task<IBaseResult> RemoveCart(int ProductID)
        {
            var User = _UserAuthorizationService.GetUser();

            var Cart = _UserCartRepository.Where(_ => _.CartUserID == User!.UserID && _.CartProductID == ProductID);
            if (Cart is null) return BaseResult.Fail("Sepette ürün bulunamadı.", HttpStatusCode.NotFound);

            _UserCartRepository.HardDelete(Cart);

            var CacheKey = $"{CacheBaseKey}{User!.UserID}";
            await _UnitOfWork.CommitAsync();

            _Cache.Remove(CacheKey);
            return BaseResult.Success("Ürün sepetten başarıyla kaldırıldı.");
        }

    }
}
