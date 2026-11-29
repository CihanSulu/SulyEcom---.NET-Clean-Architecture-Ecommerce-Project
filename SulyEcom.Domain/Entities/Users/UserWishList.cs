using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Users
{
    public class UserWishList : IBaseEntity
    {
        public int WishListID { get; set; }
        public Product Product { get; set; } = default!;
        public int WishListProductID { get; set; }
        public User User { get; set; } = default!;
        public int WishListUserID { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
