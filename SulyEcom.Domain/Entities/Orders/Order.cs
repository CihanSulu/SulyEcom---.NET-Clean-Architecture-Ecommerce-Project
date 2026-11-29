using SulyEcom.Domain.Entities.Base;
using SulyEcom.Domain.Entities.Coupons;
using SulyEcom.Domain.Entities.Users;
using SulyEcom.Domain.Enums.Order;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Orders
{
    public class Order : BaseReceiverEntity,IBaseEntity
    {
        public int OrderID { get; set; }
        public string OrderCode { get; set; } = default!;
        public decimal OrderCartTotal { get; set; }
        public OrderPaymentTypeEnum OrderPaymentType { get; set; }
        public OrderTypeEnum OrderType { get; set; }
        public User? User { get; set; }
        public int? OrderUserID { get; set; }
        public UserAddress? UserAddress { get; set; }
        public int? OrderUserAddressID { get; set; }
        public List<OrderItem> OrderItems { get; set; } = default!;
        public string? OrderNote { get; set; }
        public string OrderDevice { get; set; } = default!;
        public Coupon? Coupon { get; set; }
        public int? OrderCouponID { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
