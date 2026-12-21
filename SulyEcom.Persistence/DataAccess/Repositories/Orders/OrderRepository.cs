using Gridify;
using Gridify.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Repositories.Orders;
using SulyEcom.Domain.Entities.Orders;
using SulyEcom.Domain.Enums.Order;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Orders
{
    public class OrderRepository : BaseRepository<Order>,IOrderRepository
    {
        public OrderRepository(AppDbContext _Db) : base(_Db) { }

        public async Task<PagedResult<Order>> GetOrdersAsync(PaginationParams paginationParams, int? UserID = null)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );

            var query = OrdersWithDetails();
            if (UserID is not null)
                query = query.Where(_ => _.OrderUserID == UserID);

            var gridifyResult = await query
                .OrderByDescending(_ => _.CreateAt).ThenByDescending(_ => _.OrderID)
                .GridifyAsync(gridifyQuery);

            return new PagedResult<Order>
            {
                Items = gridifyResult.Data.ToList(),
                TotalItems = gridifyResult.Count,
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }

        public async Task<Order?> GetOrderDetailAsync(int OrderID) =>
            await OrdersWithDetails().FirstOrDefaultAsync(_ => _.OrderID == OrderID);

        public async Task<Order?> GetOrderDetailAsync(string OrderCode, int UserID) =>
            await OrdersWithDetails().FirstOrDefaultAsync(_ => _.OrderCode == OrderCode && _.OrderUserID == UserID);

        public async Task<bool> UpdateOrderTypeAsync(int OrderID, OrderTypeEnum CurrentType, OrderTypeEnum NewType)
        {
            int affectedRows = await _Db.Orders
                .Where(_ => _.OrderID == OrderID && _.OrderType == CurrentType)
                .ExecuteUpdateAsync(opt => opt
                    .SetProperty(x => x.OrderType, NewType)
                    .SetProperty(x => x.UpdateAt, DateTime.Now));

            return affectedRows == 1;
        }

        private IQueryable<Order> OrdersWithDetails() =>
            _Db.Orders
            .IgnoreQueryFilters()
            .Where(_ => !_.IsDeleted)
            .Include(_ => _.User)
            .Include(_ => _.UserAddress)
            .Include(_ => _.Coupon)
            .Include(_ => _.ReceiverCity)
            .Include(_ => _.ReceiverDistrict)
            .Include(_ => _.OrderItems).ThenInclude(_ => _.Product).ThenInclude(_ => _.ProductImages!.Where(_ => !_.IsDeleted).OrderBy(_ => _.ProductImageRanking))
            .Include(_ => _.OrderItems).ThenInclude(_ => _.Product).ThenInclude(_ => _.ProductDiscounts!.Where(_ => !_.IsDeleted))
            .AsSplitQuery()
            .AsNoTracking();
    }
}
