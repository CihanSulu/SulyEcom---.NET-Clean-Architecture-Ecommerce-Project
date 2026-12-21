using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.Orders;

namespace SulyEcom.Application.Interfaces.Features.Guest.Orders
{
    public interface IOrderService
    {
        Task<IBaseResult> GetOrders(PaginationParams Query);
        Task<IBaseResult> GetOrderDetail(int Id);
        Task<IBaseResult> GetUserOrders(PaginationParams Query);
        Task<IBaseResult> GetUserOrderDetail(string OrderCode);
        Task<IBaseResult> UpdateOrderType(UpdateOrderTypeRequest Request, int Id);
        Task<IBaseResult> CreateOrder(CreateOrderRequest Request);
    }
}
