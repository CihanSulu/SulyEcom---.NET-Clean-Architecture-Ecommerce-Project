namespace SulyEcom.Application.Models.User;
public record UserCartRequest(List<UserCartItemRequest> CartItems);
public record UserCartItemRequest(int ProductID,int ProductQuantity);


