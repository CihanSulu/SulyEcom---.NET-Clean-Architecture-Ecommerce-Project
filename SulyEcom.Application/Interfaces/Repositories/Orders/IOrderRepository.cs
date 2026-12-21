using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Domain.Enums.Order;

namespace SulyEcom.Application.Interfaces.Repositories.Orders
{
    public interface IOrderRepository : IBaseRepository<Order>
    {
        Task<PagedResult<Order>> GetOrdersAsync(PaginationParams paginationParams, int? UserID = null);
        Task<Order?> GetOrderDetailAsync(int OrderID);
        Task<Order?> GetOrderDetailAsync(string OrderCode, int UserID);
        Task<bool> UpdateOrderTypeAsync(int OrderID, OrderTypeEnum CurrentType, OrderTypeEnum NewType);
    }
}
