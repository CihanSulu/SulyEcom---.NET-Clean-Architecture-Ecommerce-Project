using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.Orders;

namespace SulyEcom.Application.Interfaces.Features.Guest.Orders
{
    public interface IOrderService
    {
        Task<IBaseResult> CreateOrder(CreateOrderRequest Request);
    }
}
