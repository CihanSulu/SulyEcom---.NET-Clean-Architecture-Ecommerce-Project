using SulyEcom.Application.DTO.Base;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.DTO.Features.Users
{
    public class UserAddressDto : BaseReceiverDto
    {
        public int UserAddressID { get; set; }
        public User User { get; set; } = default!;
        public string UserAddressTitle { get; set; } = default!;
        public DateTime CreateAt { get; set; }
    }
}
