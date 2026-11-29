using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;

namespace SulyEcom.Application.Interfaces.Features.Guest.Categories
{
    public interface ICategoryService
    {
        Task<IBaseResult> GetCategories();
        Task<IBaseResult> GetCategoryDetail(PaginationParams query,int id);
    }
}
