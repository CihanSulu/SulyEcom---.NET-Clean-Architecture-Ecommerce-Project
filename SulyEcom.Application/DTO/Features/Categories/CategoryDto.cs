using SulyEcom.Application.DTO.Base;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Application.DTO.Features.Categories
{
    public class CategoryDto
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = default!;
        public string CategorySlug { get; set; } = default!;
        public string? CategoryCoverImgUrl { get; set; }
        public List<CategoryDto>? SubCategories { get; set; }
    }
}
