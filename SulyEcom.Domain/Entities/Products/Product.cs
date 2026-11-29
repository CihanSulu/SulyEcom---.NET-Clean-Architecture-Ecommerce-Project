using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Products
{
    public class Product : IBaseEntity
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = default!;
        public string ProductSlug { get; set; } = default!;
        public string? ProductDescription { get; set; }
        public decimal ProductPrice { get; set; }
        public int ProductStock { get; set; }
        public bool ProductIsPopular { get; set; }
        public decimal ProductRate { get; set; }
        public List<ProductComment>? ProductComments { get; set; }
        public List<ProductImage>? ProductImages { get; set; }
        public List<ProductDiscount>? ProductDiscounts { get; set; }
        public List<ProductCategory>? ProductCategories { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
