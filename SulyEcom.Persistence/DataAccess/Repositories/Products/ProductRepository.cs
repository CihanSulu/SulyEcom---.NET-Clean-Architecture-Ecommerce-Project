using Gridify;
using Gridify.EntityFramework;
using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Products
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext Db) : base(Db) { }

        public async Task<PagedResult<Product>> GetProductsAsync(PaginationParams paginationParams)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );
            var gridifyResult = await _Db.Products
                .Include(_ => _.ProductImages!.OrderBy(_ => _.ProductImageRanking))
                .Include(_ => _.ProductDiscounts!.OrderByDescending(_ => _.CreateAt))
                .AsNoTracking().GridifyAsync(gridifyQuery);

            return new PagedResult<Product>
            {
                Items = gridifyResult.Data.ToList(),
                TotalItems = gridifyResult.Count,
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }

        public async Task<PagedResult<Product>> GetProductsByCategoryAsync(PaginationParams paginationParams, int categoryId)
        {
            var gridifyQuery = new GridifyQuery(
                paginationParams.Page,
                paginationParams.PageSize,
                paginationParams.Filter,
                paginationParams.OrderBy
            );

            var gridifyResult = await _Db.Products
                .Where(_ => _.ProductCategories!.Any(pc =>
                    pc.ProductCategoryCategoryID == categoryId ||
                    pc.Category.CategoryParentID == categoryId))
                .Include(_ => _.ProductImages!.OrderBy(_ => _.ProductImageRanking))
                .Include(_ => _.ProductDiscounts!.OrderByDescending(_ => _.CreateAt))
                .OrderByDescending(_ => _.CreateAt).ThenByDescending(_ => _.ProductID)
                .AsNoTracking().GridifyAsync(gridifyQuery);

            return new PagedResult<Product>
            {
                Items = gridifyResult.Data.ToList(),
                TotalItems = gridifyResult.Count,
                Page = paginationParams.Page,
                PageSize = paginationParams.PageSize
            };
        }

        public async Task<Product?> GetProductDetailAsync(int id) =>
            await _Db.Products
            .Where(_ => _.ProductID == id)
            .Include(_ => _.ProductImages!.OrderBy(_ => _.ProductImageRanking))
            .Include(_ => _.ProductDiscounts!.OrderByDescending(_ => _.CreateAt))
            .Include(_ => _.ProductCategories)!.ThenInclude(_ => _.Category)
            .AsNoTracking().FirstOrDefaultAsync();

        public async Task<List<Product>> GetProductsForOrderAsync(IEnumerable<int> productIds, CancellationToken cancellationToken = default)
        {
            var distinctIds = productIds.Distinct().ToArray();
            return await _Db.Products
                .AsNoTracking()
                .Where(p => distinctIds.Contains(p.ProductID))
                .Include(p => p.ProductDiscounts)   // indirimli birim fiyat hesabı için
                .Include(p => p.ProductCategories)  // kuponun kategori kısıtı kontrolü için
                .ToListAsync(cancellationToken);
        }

        // Stok tek SQL ile ve koşullu düşülür:
        // UPDATE tbl_products SET product_stock = product_stock - @qty WHERE product_id = @id AND product_stock >= @qty
        // Aynı anda gelen iki sipariş son ürünü birlikte alamaz: ikincisinde etkilenen satır sayısı 0 olur.
        public async Task<bool> DecreaseStockAsync(int productId, int quantity, CancellationToken cancellationToken = default)
        {
            int affectedRows = await _Db.Products
                .Where(p => p.ProductID == productId && p.ProductStock >= quantity)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.ProductStock, p => p.ProductStock - quantity)
                    .SetProperty(p => p.UpdateAt, DateTime.Now), cancellationToken);   // ExecuteUpdate interceptor'a uğramaz

            return affectedRows == 1;
        }

        public async Task IncreaseStockAsync(int productId, int quantity) =>
            await _Db.Products
            .IgnoreQueryFilters()
            .Where(_ => _.ProductID == productId)
            .ExecuteUpdateAsync(opt => opt
                .SetProperty(x => x.ProductStock, x => x.ProductStock + quantity)
                .SetProperty(x => x.UpdateAt, DateTime.Now));
    }
}
