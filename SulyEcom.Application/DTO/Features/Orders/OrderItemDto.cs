using SulyEcom.Application.DTO.Features.Products;

namespace SulyEcom.Application.DTO.Features.Orders
{
    public class OrderItemDto
    {
        public ProductDto Product { get; set; } = default!;
        public decimal OrderItemPrice { get; set; }
        public int OrderItemQuantity { get; set; }
    }
}
