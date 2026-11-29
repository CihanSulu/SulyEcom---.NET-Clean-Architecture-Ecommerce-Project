using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Products;

namespace SulyEcom.Application.DTO.Features.Categories
{
    public class CategoryProductDto
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = default!;
        public string CategorySlug { get; set; } = default!;
        public string? CategoryCoverImgUrl { get; set; }
        public PagedResult<ProductListDto> Products { get; set; } = new();
    }
}
