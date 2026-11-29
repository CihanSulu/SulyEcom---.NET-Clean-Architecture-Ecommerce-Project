using SulyEcom.Application.DTO.Base;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Application.DTO.Features.Products
{
    public class ProductListDto : BaseCalculatorPriceDTO,IBaseDTO
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = default!;
        public string ProductSlug { get; set; } = default!;
        public int ProductStock { get; set; }
        public bool ProductIsPopular { get; set; }
        public decimal ProductRate { get; set; }
        public List<ProductImageDto>? ProductImages { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
