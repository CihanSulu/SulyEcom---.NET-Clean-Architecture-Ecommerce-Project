using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Products
{
    public class ProductImage : IBaseEntity
    {
        public int ProductImageID { get; set; }
        public Product Product { get; set; } = default!;
        public int ProductImageProductID { get; set; }
        public string ProductImageOriginalPath { get; set; } = default!;
        public string ProductImageMediumPath { get; set; } = default!;
        public string ProductImageLargePath { get; set; } = default!;
        public string ProductImageThumbnailPath { get; set; } = default!;
        public bool ProductImageIsCover { get; set; }
        public int ProductImageRanking { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
