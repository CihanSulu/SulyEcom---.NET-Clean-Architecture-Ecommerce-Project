using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Domain.Entities.Categories;

namespace SulyEcom.Application.Interfaces.Repositories.Categories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<List<Category>> GetAllCategoriesAsync();
    }
}
