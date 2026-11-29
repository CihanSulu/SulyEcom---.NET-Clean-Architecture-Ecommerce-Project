namespace SulyEcom.Application.Models.Orders;
public record CreateOrderItemRequest(int OrderItemProductID, decimal OrderItemPrice, int OrderItemQuantity);

