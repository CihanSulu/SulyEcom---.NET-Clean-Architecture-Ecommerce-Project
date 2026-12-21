using SulyEcom.Domain.Enums.Order;

namespace SulyEcom.Application.Models.Orders;
public record UpdateOrderTypeRequest(OrderTypeEnum OrderType);
