using SulyEcom.Application.Interfaces.Repositories.Orders;
using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Orders
{
    public class OrderRepository : BaseRepository<Order>,IOrderRepository
    {
        public OrderRepository(AppDbContext _Db) : base(_Db) { }
    }
}
