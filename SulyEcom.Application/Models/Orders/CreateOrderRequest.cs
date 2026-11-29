using SulyEcom.Domain.Enums.Order;

namespace SulyEcom.Application.Models.Orders;
public record CreateOrderRequest(
    decimal OrderCartTotal,
    OrderPaymentTypeEnum OrderPaymentType,
    int? OrderUserAddressID,
    List<CreateOrderItemRequest> OrderItems,
    string? OrderNote,
    string OrderDevice,
    string? OrderCouponCode,
    string ReceiverName,
    string ReceiverSurname,
    string ReceiverPhone,
    string ReceiverEmailAddress,
    int ReceiverCityID,
    int ReceiverDistrictID,
    string ReceiverFullAddress
);

