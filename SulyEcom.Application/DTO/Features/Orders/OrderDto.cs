using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Coupons;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Domain.Enums.Order;

namespace SulyEcom.Application.DTO.Features.Orders
{
    public class OrderDto : BaseReceiverDto
    {
        public int OrderID { get; set; }
        public string OrderCode { get; set; } = default!;
        public decimal OrderCartTotal { get; set; }
        public OrderPaymentTypeEnum OrderPaymentType { get; set; }
        public OrderTypeEnum OrderType { get; set; }
        public UserDto? User { get; set; }
        public UserAddressDto? UserAddress { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = default!;
        public string? OrderNote { get; set; }
        public string OrderDevice { get; set; } = default!;
        public CouponDto? Coupon { get; set; }
        public DateTime CreateAt { get; set; }
    }
}
