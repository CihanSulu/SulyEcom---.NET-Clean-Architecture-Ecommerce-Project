namespace SulyEcom.Application.DTO.Features.Products
{
    public class ProductImageDto
    {
        public string ProductImageMediumPath { get; set; } = default!;
        public string ProductImageLargePath { get; set; } = default!;
        public string ProductImageThumbnailPath { get; set; } = default!;
        public bool ProductImageIsCover { get; set; }
        public int ProductImageRanking { get; set; }
    }
}
