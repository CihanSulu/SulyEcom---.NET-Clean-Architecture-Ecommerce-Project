using Microsoft.EntityFrameworkCore;
using SulyEcom.Application.Interfaces.Repositories.Categories;
using SulyEcom.Domain.Entities.Categories;
using SulyEcom.Persistence.DataAccess.Context;
using SulyEcom.Persistence.DataAccess.Repositories.Base;

namespace SulyEcom.Persistence.DataAccess.Repositories.Categories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext _Db) : base(_Db) { }

        public async Task<List<Category>> GetAllCategoriesAsync() =>
            await _Db.Categories
            .Where(_ => _.CategoryParentID == null)
            .Include(_ => _.SubCategories)
            .OrderByDescending(_ => _.CreateAt)
            .AsNoTracking().ToListAsync();
    }
}
