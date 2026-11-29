using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Users
{
    public class UserCart : IBaseEntity
    {
        public int CartID { get; set; }
        public Product Product { get; set; } = default!;
        public int CartProductID { get; set; }
        public int CartProductQuantity { get; set; }
        public User User { get; set; } = default!;
        public int CartUserID { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
