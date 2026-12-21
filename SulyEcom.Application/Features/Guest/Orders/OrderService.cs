using AutoMapper;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Orders;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Application.Interfaces.Authorization;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Orders;
using SulyEcom.Application.Interfaces.Repositories.Coupons;
using SulyEcom.Application.Interfaces.Repositories.Locations;
using SulyEcom.Application.Interfaces.Repositories.Orders;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.Orders;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Domain.Enums.Coupons;
using SulyEcom.Domain.Enums.Order;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;

namespace SulyEcom.Application.Features.Guest.Orders
{
    public class OrderService(
        IOrderRepository _OrderRepository,
        IProductRepository _ProductRepository,
        IMapper _Mapper,
        ICouponRepository _CouponRepository,
        IUserAuthorizationService _UserAuthorizationService,
        ICouponLogRepository _CouponLogRepository,
        IUserAddressRepository _UserAddressRepository,
        ICityRepository _CityRepository,
        IDistrictRepository _DistrictRepository,
        IUnitOfWork _UnitOfWork
        ) : IOrderService
    {
        private static readonly CultureInfo TrCulture = new("tr-TR");
        private const string OrderCodeChars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private sealed record OrderLine(int ProductID, decimal UnitPrice, int Quantity, HashSet<int> CategoryIDs)
        {
            public decimal LineTotal => UnitPrice * Quantity;
        }
        private sealed record CouponResult(Coupon? Coupon, decimal Discount, string? Error);

        public async Task<IBaseResult> GetOrders(PaginationParams Query)
        {
            var Orders = await _OrderRepository.GetOrdersAsync(Query);
            return BaseResult<PagedResult<OrderDto>>.Success(MapOrders(Orders));
        }

        public async Task<IBaseResult> GetOrderDetail(int Id)
        {
            var Order = await _OrderRepository.GetOrderDetailAsync(Id);
            if (Order is null) return BaseResult.Fail("Sipariş bulunamadı.", HttpStatusCode.NotFound);

            return BaseResult<OrderDto>.Success(_Mapper.Map<OrderDto>(Order));
        }

        public async Task<IBaseResult> GetUserOrders(PaginationParams Query)
        {
            var User = _UserAuthorizationService.GetUser();

            var Orders = await _OrderRepository.GetOrdersAsync(Query, User!.UserID);
            return BaseResult<PagedResult<OrderDto>>.Success(MapOrders(Orders));
        }

        public async Task<IBaseResult> GetUserOrderDetail(string OrderCode)
        {
            var User = _UserAuthorizationService.GetUser();

            var Order = await _OrderRepository.GetOrderDetailAsync(OrderCode, User!.UserID);
            if (Order is null) return BaseResult.Fail("Sipariş bulunamadı.", HttpStatusCode.NotFound);

            return BaseResult<OrderDto>.Success(_Mapper.Map<OrderDto>(Order));
        }

        public async Task<IBaseResult> UpdateOrderType(UpdateOrderTypeRequest Request, int Id)
        {
            var Order = await _OrderRepository.GetOrderDetailAsync(Id);
            if (Order is null) return BaseResult.Fail("Sipariş bulunamadı.", HttpStatusCode.NotFound);
            if (Order.OrderType is OrderTypeEnum.Cancelled or OrderTypeEnum.Return)
                return BaseResult.Fail("İptal veya iade edilmiş siparişin durumu değiştirilemez.", HttpStatusCode.BadRequest);

            await _UnitOfWork.BeginTransactionAsync();
            try
            {
                if (!await _OrderRepository.UpdateOrderTypeAsync(Id, Order.OrderType, Request.OrderType))
                {
                    await _UnitOfWork.RollbackTransactionAsync();
                    return BaseResult.Fail("Sipariş durumu değişmiş. Lütfen tekrar deneyin.", HttpStatusCode.Conflict);
                }

                if (Request.OrderType is OrderTypeEnum.Cancelled or OrderTypeEnum.Return)
                {
                    foreach (var Item in Order.OrderItems.OrderBy(_ => _.OrderItemProductID))
                        await _ProductRepository.IncreaseStockAsync(Item.OrderItemProductID, Item.OrderItemQuantity);
                }

                await _UnitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _UnitOfWork.RollbackTransactionAsync();
                throw;
            }

            return BaseResult.Success("Sipariş durumu başarıyla güncellendi.");
        }

        public async Task<IBaseResult> CreateOrder(CreateOrderRequest Request)
        {
            var User = _UserAuthorizationService.GetUser();

            //Product Check
            int[] ProductCodes = Request.OrderItems.Select(_ => _.OrderItemProductID).Distinct().ToArray();
            var existingProducts = await _ProductRepository.GetProductsForOrderAsync(ProductCodes);
            var existingSet = existingProducts.Select(_ => _.ProductID).ToHashSet();

            int[] missingProductIds = ProductCodes.Where(id => !existingSet.Contains(id)).ToArray();
            if (missingProductIds.Length > 0) return BaseResult.Fail($"Geçersiz ürün ID'leri: {string.Join(", ", missingProductIds)}", HttpStatusCode.BadRequest);

            //Product Price Total
            // Birim fiyat = ürün indirimleri uygulanmış fiyat (ürün listesinde gösterilen ProductDiscountPrice ile aynı hesap)
            var ProductsDto = _Mapper.Map<List<ProductDto>>(existingProducts).ToDictionary(_ => _.ProductID);
            var ProductCategoryIDs = existingProducts.ToDictionary(
                _ => _.ProductID,
                _ => _.ProductCategories?.Select(pc => pc.ProductCategoryCategoryID).ToHashSet() ?? new HashSet<int>());

            // Aynı ürün birden fazla satırda gelirse adetleri birleştirilir
            var Lines = Request.OrderItems
                .GroupBy(_ => _.OrderItemProductID)
                .Select(_ => new OrderLine(
                    _.Key,
                    ProductsDto[_.Key].ProductDiscountPrice,
                    _.Sum(i => i.OrderItemQuantity),
                    ProductCategoryIDs[_.Key]))
                .ToList();

            //Stock Check
            // Kullanıcıya erken ve anlaşılır hata vermek için. Asıl garanti, kayıt sırasındaki koşullu stok düşmedir.
            var OutOfStock = Lines.Where(_ => _.Quantity > ProductsDto[_.ProductID].ProductStock).ToList();
            if (OutOfStock.Count > 0)
                return BaseResult.Fail($"Yetersiz stok: {string.Join(", ", OutOfStock.Select(_ => StockText(ProductsDto[_.ProductID])))}", HttpStatusCode.BadRequest);

            //City & District Check
            int CityID = Request.ReceiverCityID, DistrictID = Request.ReceiverDistrictID;
            if (!await _CityRepository.AnyAsync(_ => _.CityID == CityID))
                return BaseResult.Fail("Geçersiz il seçimi.", HttpStatusCode.BadRequest);
            if (!await _DistrictRepository.AnyAsync(_ => _.DistrictID == DistrictID && _.DistrictCityID == CityID))
                return BaseResult.Fail("Seçilen ilçe, seçilen ile ait değil.", HttpStatusCode.BadRequest);

            decimal SubTotal = Lines.Sum(_ => _.LineTotal);

            //Coupon
            Coupon? Coupon = null;
            decimal CouponDiscount = 0;
            if (!string.IsNullOrWhiteSpace(Request.OrderCouponCode))
            {
                var CouponCheck = await CheckCouponAsync(Request.OrderCouponCode, User, Lines, SubTotal);
                if (CouponCheck.Error is not null) return BaseResult.Fail(CouponCheck.Error, HttpStatusCode.BadRequest);

                Coupon = CouponCheck.Coupon;
                CouponDiscount = CouponCheck.Discount;
            }

            decimal CartTotal = SubTotal - CouponDiscount;

            // İstekteki tutar sunucunun hesapladığı tutarla birebir aynı olmalı (fiyat değişmiş ya da istek değiştirilmiş olabilir)
            if (CartTotal != Request.OrderCartTotal)
                return BaseResult.Fail($"Sepet tutarı güncel fiyatlarla uyuşmuyor. Güncel tutar: {FormatPrice(CartTotal)} TL", HttpStatusCode.BadRequest);

            // Kayıtlı adres sadece giriş yapmış kullanıcının kendi adresi olabilir; misafirde yok sayılır
            int? UserAddressID = null;
            if (User is not null && Request.OrderUserAddressID is not null)
            {
                int AddressID = Request.OrderUserAddressID.Value;
                bool IsOwnAddress = await _UserAddressRepository.AnyAsync(_ => _.UserAddressID == AddressID && _.UserAddressUserID == User.UserID);
                if (!IsOwnAddress) return BaseResult.Fail("Geçersiz kullanıcı adresi.", HttpStatusCode.BadRequest);
                UserAddressID = AddressID;
            }

            var Order = new Order
            {
                OrderCode = GenerateOrderCode(),
                OrderCartTotal = CartTotal,
                OrderPaymentType = Request.OrderPaymentType,
                OrderType = OrderTypeEnum.NewOrder,
                OrderUserID = User?.UserID,
                OrderUserAddressID = UserAddressID,
                OrderNote = Request.OrderNote,
                OrderDevice = Request.OrderDevice,
                OrderCouponID = Coupon?.CouponID,
                ReceiverName = Request.ReceiverName,
                ReceiverSurname = Request.ReceiverSurname,
                ReceiverPhone = Request.ReceiverPhone,
                ReceiverEmailAddress = Request.ReceiverEmailAddress,
                ReceiverCityID = Request.ReceiverCityID,
                ReceiverDistrictID = Request.ReceiverDistrictID,
                ReceiverFullAddress = Request.ReceiverFullAddress,
                // Kalemlere istekteki değil, sunucunun hesapladığı birim fiyat yazılır
                OrderItems = Lines.Select(_ => new OrderItem
                {
                    OrderItemProductID = _.ProductID,
                    OrderItemPrice = _.UnitPrice,
                    OrderItemQuantity = _.Quantity
                }).ToList()
            };
            // Stok düşme + sipariş + kalemler + kupon kaydı tek transaction: biri başarısız olursa hiçbiri yazılmaz
            await _UnitOfWork.BeginTransactionAsync();
            try
            {
                // Ürünler id sırasıyla işlenir: aynı ürünleri içeren iki sipariş birbirini kilitlemesin (deadlock)
                foreach (var Line in Lines.OrderBy(_ => _.ProductID))
                {
                    // Ön kontrolden sonra başka bir sipariş stoğu bitirmiş olabilir
                    if (!await _ProductRepository.DecreaseStockAsync(Line.ProductID, Line.Quantity))
                    {
                        await _UnitOfWork.RollbackTransactionAsync();
                        return BaseResult.Fail($"Yetersiz stok: {ProductsDto[Line.ProductID].ProductName}. Lütfen sepetinizi güncelleyin.", HttpStatusCode.BadRequest);
                    }
                }

                await _OrderRepository.AddAsync(Order);

                if (Coupon is not null)
                {
                    await _CouponLogRepository.AddAsync(new CouponLog
                    {
                        CouponLogCouponID = Coupon.CouponID,
                        Order = Order,  // id'si henüz yok; EF kaydederken siparişin id'sini buraya yazar
                        CouponLogUserID = User?.UserID
                    });
                }

                await _UnitOfWork.CommitAsync();
                await _UnitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _UnitOfWork.RollbackTransactionAsync();
                throw;
            }

            return BaseResult<CreateOrderResponse>.Success(
                new CreateOrderResponse(Order.OrderCode, Order.OrderCartTotal, CouponDiscount),
                "Siparişiniz başarıyla alındı.",
                HttpStatusCode.Created);
        }

        private async Task<CouponResult> CheckCouponAsync(string CouponCode, UserAuthorizationInfoDto? User, List<OrderLine> Lines, decimal SubTotal)
        {
            // Kupon kodları büyük harfle saklanıyor (CouponService ile aynı normalizasyon)
            var Coupon = await _CouponRepository.GetCoupon(CouponCode.Trim().ToUpperInvariant());
            if (Coupon is null) return Invalid("Geçersiz kupon.");

            if (!Coupon.CouponActive) return Invalid("Bu kupon aktif değil.");

            // null olan kısıtlar dikkate alınmaz
            var Now = DateTime.Now;
            if (Coupon.CouponStartDate is not null && Now < Coupon.CouponStartDate)
                return Invalid("Bu kupon henüz kullanıma açılmadı.");
            if (Coupon.CouponEndDate is not null && Now > Coupon.CouponEndDate)
                return Invalid("Bu kuponun süresi dolmuş.");

            if (Coupon.CouponOnlyIsUser && User is null)
                return Invalid("Bu kupon sadece üyeler tarafından kullanılabilir.");

            // Kişi başı limit misafirde takip edilemez (CouponLog'da kullanıcı yok), bu yüzden giriş istenir
            if (Coupon.CouponUserLimit is not null && User is null)
                return Invalid("Bu kuponu kullanmak için giriş yapmalısınız.");

            if (Coupon.CouponTotalUsageLimit is not null)
            {
                int TotalUsage = await _CouponLogRepository.CountAsync(_ => _.CouponLogCouponID == Coupon.CouponID);
                if (TotalUsage >= Coupon.CouponTotalUsageLimit)
                    return Invalid("Bu kuponun kullanım limiti dolmuş.");
            }

            if (Coupon.CouponUserLimit is not null)
            {
                int UserID = User!.UserID;
                int UserUsage = await _CouponLogRepository.CountAsync(_ => _.CouponLogCouponID == Coupon.CouponID && _.CouponLogUserID == UserID);
                if (UserUsage >= Coupon.CouponUserLimit)
                    return Invalid("Bu kuponu kullanım hakkınız dolmuş.");
            }

            // Minimum sepet tutarı, ürün indirimleri uygulanmış tüm sepet üzerinden kontrol edilir
            if (Coupon.CouponMinimumCartTotal is not null && SubTotal < Coupon.CouponMinimumCartTotal)
                return Invalid($"Bu kupon en az {FormatPrice(Coupon.CouponMinimumCartTotal.Value)} TL tutarındaki sepetlerde geçerlidir.");

            // Kategori kısıtı: liste boşsa kupon tüm sepete uygulanır.
            // Doluysa sadece o kategorilerdeki ve onların alt kategorilerindeki ürünlere uygulanır.
            decimal EligibleTotal = SubTotal;
            if (Coupon.CouponCategories is { Count: > 0 })
            {
                var CouponCategoryIDs = Coupon.CouponCategories
                    .SelectMany(_ => (_.Category?.SubCategories ?? [])
                        .Select(s => s.CategoryID)
                        .Append(_.CouponCategoryCategoryID))
                    .ToHashSet();

                var EligibleLines = Lines.Where(_ => _.CategoryIDs.Overlaps(CouponCategoryIDs)).ToList();
                if (EligibleLines.Count == 0)
                    return Invalid("Sepetinizde bu kuponun geçerli olduğu kategoride ürün bulunmuyor.");

                EligibleTotal = EligibleLines.Sum(_ => _.LineTotal);
            }

            decimal Discount = Coupon.CouponType switch
            {
                DiscountTypeEnum.Fixed => Coupon.CouponValue,
                DiscountTypeEnum.Percentage => Math.Round(EligibleTotal * Coupon.CouponValue / 100m, 2, MidpointRounding.AwayFromZero),
                _ => 0m
            };
            if (Discount <= 0) return Invalid("Geçersiz kupon.");

            // İndirim, uygulandığı tutarı geçemez (sepet eksiye düşmesin)
            Discount = Math.Min(Discount, EligibleTotal);

            return new CouponResult(Coupon, Discount, null);
        }

        private PagedResult<OrderDto> MapOrders(PagedResult<Order> Orders) => new PagedResult<OrderDto>()
        {
            Items = _Mapper.Map<List<OrderDto>>(Orders.Items),
            TotalItems = Orders.TotalItems,
            Page = Orders.Page,
            PageSize = Orders.PageSize
        };

        private static CouponResult Invalid(string Error) => new(null, 0, Error);

        private static string FormatPrice(decimal Price) => Price.ToString("N2", TrCulture);

        private static string StockText(ProductDto Product) =>
            Product.ProductStock > 0 ? $"{Product.ProductName} (stokta {Product.ProductStock} adet)" : $"{Product.ProductName} (stokta yok)";

        // Örn: SE261123K7P2QX (SE + yyMMdd + 6 rastgele karakter = 14 karakter, kolon limiti 20)
        private static string GenerateOrderCode() =>
            $"SE{DateTime.Now:yyMMdd}{RandomNumberGenerator.GetString(OrderCodeChars, 6)}";
    }
}
