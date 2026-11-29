using SulyEcom.Domain.Entities.Categories;
using SulyEcom.Domain.Entities.Products;

namespace SulyEcom.Application.DTO.Features.Products
{
    public class ProductCategoryDto
    {
        public ProductListDto Product { get; set; } = default!;
    }
}
