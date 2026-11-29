using SulyEcom.Domain.Entities.Products;

namespace SulyEcom.Domain.Entities.Orders
{
    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public Order Order { get; set; } = default!;
        public int OrderItemOrderID { get; set; }
        public Product Product { get; set; } = default!;
        public int OrderItemProductID { get; set; }
        public decimal OrderItemPrice { get; set; }
        public int OrderItemQuantity { get; set; }
    }
}
