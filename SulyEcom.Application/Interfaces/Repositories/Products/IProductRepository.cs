using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Products;

namespace SulyEcom.Application.Interfaces.Repositories.Products
{
    public interface IProductRepository : IBaseRepository<Product>  
    {
        Task<PagedResult<Product>> GetProductsAsync(PaginationParams paginationParams);
        Task<PagedResult<Product>> GetProductsByCategoryAsync(PaginationParams paginationParams, int categoryId);
        Task<Product?> GetProductDetailAsync(int id);
        Task<List<Product>> GetProductsForOrderAsync(IEnumerable<int> productIds, CancellationToken cancellationToken = default);
        Task<bool> DecreaseStockAsync(int productId, int quantity, CancellationToken cancellationToken = default);
        Task IncreaseStockAsync(int productId, int quantity);
    }
}
