using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Products
{
    public class ProductCategoryRepository : BaseRepository<ProductCategory>, IProductCategoryRepository
    {
        public ProductCategoryRepository(AppDbContext _Db) : base(_Db) { }
    }
}
