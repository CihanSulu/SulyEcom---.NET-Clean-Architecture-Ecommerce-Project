using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Enums;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Enums;
using SulyEcom.Domain.Enums.Comments;
using SulyEcom.Domain.Enums.Coupons;
using SulyEcom.Domain.Enums.Order;
using SulyEcom.Domain.Enums.Users;
using System.ComponentModel;
using System.Reflection;

namespace SulyEcom.Application.Features.Guest.Enums
{
    public class EnumService : IEnumService
    {
        public IBaseResult GetDiscountTypes() => BaseResult<List<EnumItemDto>>.Success(GetEnumList<DiscountTypeEnum>());
        public IBaseResult GetOrderPaymentTypes() => BaseResult<List<EnumItemDto>>.Success(GetEnumList<OrderPaymentTypeEnum>());
        public IBaseResult GetOrderTypes() => BaseResult<List<EnumItemDto>>.Success(GetEnumList<OrderTypeEnum>());
        public IBaseResult GetProductCommentStars() => BaseResult<List<EnumItemDto>>.Success(GetEnumList<ProductCommentStarEnum>());
        public IBaseResult GetUserRoles() => BaseResult<List<EnumItemDto>>.Success(GetEnumList<UserRoleEnum>());

        private static List<EnumItemDto> GetEnumList<TEnum>() where TEnum : struct, Enum
        {
            return Enum.GetValues<TEnum>()
                .Select(e =>
                {
                    var field = typeof(TEnum).GetField(e.ToString());
                    var description = field?
                        .GetCustomAttribute<DescriptionAttribute>()?
                        .Description;

                    return new EnumItemDto(
                        Value: Convert.ToInt32(e),
                        Name: e.ToString()
                    );
                })
                .ToList();
        }
    }
}
