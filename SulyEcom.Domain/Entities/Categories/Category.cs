using SulyEcom.Domain.Entities.Base;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Categories
{
    public class Category : IBaseEntity
    {
        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = default!;
        public string CategorySlug { get; set; } = default!;
        public string? CategoryCoverImgUrl { get; set; }
        public List<Category>? SubCategories { get; set; }
        public int? CategoryParentID { get; set; }
        public List<ProductCategory>? CategoryProducts { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
