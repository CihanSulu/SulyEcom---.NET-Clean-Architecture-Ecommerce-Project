using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Models.Categories;

namespace SulyEcom.Application.Interfaces.Features.Guest.Categories
{
    public interface ICategoryService
    {
        Task<IBaseResult> GetCategories();
        Task<IBaseResult> GetCategoryDetail(PaginationParams query,int id);
        Task<IBaseResult> CreateCategoryAsync(CategoryRequest Request, CancellationToken cancellationToken);
        Task<IBaseResult> UpdateCategoryAsync(CategoryRequest Request, int Id, CancellationToken cancellationToken);
        Task<IBaseResult> DeleteCategoryAsync(int Id);
    }
}
