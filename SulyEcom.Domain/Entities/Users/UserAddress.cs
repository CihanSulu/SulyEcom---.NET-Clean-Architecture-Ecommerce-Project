using SulyEcom.Domain.Entities.Base;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Users
{
    public class UserAddress : BaseReceiverEntity,IBaseEntity
    {
        public int UserAddressID { get; set; }
        public User User { get; set; } = default!;
        public int UserAddressUserID { get; set; }
        public string UserAddressTitle { get; set; } = default!;
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }

    }
}
