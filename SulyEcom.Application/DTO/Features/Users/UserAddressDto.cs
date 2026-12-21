using SulyEcom.Application.DTO.Base;

namespace SulyEcom.Application.DTO.Features.Users
{
    public class UserAddressDto : BaseReceiverDto
    {
        public int UserAddressID { get; set; }
        public string UserAddressTitle { get; set; } = default!;
        public DateTime CreateAt { get; set; }
    }
}
