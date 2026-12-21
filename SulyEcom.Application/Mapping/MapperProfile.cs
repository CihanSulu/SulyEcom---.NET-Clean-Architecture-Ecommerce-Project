using AutoMapper;
using SulyEcom.Application.DTO.Features.Categories;
using SulyEcom.Application.DTO.Features.Coupons;
using SulyEcom.Application.DTO.Features.Locations;
using SulyEcom.Application.DTO.Features.Orders;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.DTO.Features.SiteConfigs;
using SulyEcom.Application.DTO.Features.Slider;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Application.Models.Coupons;
using SulyEcom.Application.Models.Products;
using SulyEcom.Application.Models.SiteConfigs;
using SulyEcom.Application.Models.User;
using SulyEcom.Domain.Entities.Categories;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Domain.Entities.Locations;
using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Entities.SiteConfigs;
using SulyEcom.Domain.Entities.Sliders;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.Mapping
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<Product, ProductListDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ProductRequest, Product>();
            CreateMap<ProductCategory, ProductCategoryDto>().ReverseMap();
            CreateMap<ProductComment, ProductCommentDto>().ReverseMap();
            CreateMap<ProductComment, ProductCommentRequest>().ReverseMap();
            CreateMap<ProductDiscount, ProductDiscountDto>().ReverseMap();
            CreateMap<ProductDiscountRequest, ProductDiscount>();
            CreateMap<ProductImage, ProductImageDto>().ReverseMap();
            CreateMap<Category, CategoryDto>().ReverseMap();
            CreateMap<Category, CategoryProductDto>().ForMember(d => d.Products, o => o.Ignore());
            CreateMap<UserAuthorizationDto, UserLoginDto>().ReverseMap();
            CreateMap<User, UserRegisterRequest>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<UserUpdateRequest, User>();
            CreateMap<UserCart, UserCartDto>().ReverseMap();
            CreateMap<UserAddress, UserAddressDto>().ReverseMap();
            CreateMap<UserAddressRequest, UserAddress>();
            CreateMap<Coupon, CouponDto>().ReverseMap();
            CreateMap<CouponRequest, Coupon>();
            CreateMap<CouponCategory, CouponCategoryDto>().ReverseMap();
            CreateMap<CouponLog, CouponLogDto>().ReverseMap();
            CreateMap<City, CityDto>().ReverseMap();
            CreateMap<District, DistrictDto>().ReverseMap();
            CreateMap<Order, OrderDto>().ReverseMap();
            CreateMap<OrderItem, OrderItemDto>().ReverseMap();
            CreateMap<Slider, SliderDTO>().ReverseMap();
            CreateMap<SiteConfig, SiteConfigDto>().ReverseMap();
            CreateMap<UpdateSiteConfigRequest, SiteConfig>().ReverseMap();
        }
    }
}
