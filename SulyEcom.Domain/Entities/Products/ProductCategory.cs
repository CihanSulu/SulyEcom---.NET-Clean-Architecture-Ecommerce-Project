using SulyEcom.Domain.Entities.Categories;

namespace SulyEcom.Domain.Entities.Products
{
    public class ProductCategory
    {
        public int ProductCategoryID { get; set; }
        public Product Product { get; set; } = default!;
        public int ProductCategoryProductID { get; set; }
        public Category Category { get; set; } = default!;
        public int ProductCategoryCategoryID { get; set; }
    }
}
