namespace SulyEcom.Application.Models.Orders;
public record CreateOrderResponse(string OrderCode, decimal OrderCartTotal, decimal CouponDiscount);
