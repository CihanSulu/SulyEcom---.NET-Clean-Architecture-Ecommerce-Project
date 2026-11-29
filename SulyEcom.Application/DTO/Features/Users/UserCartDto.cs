using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Domain.Entities.Users;

namespace SulyEcom.Application.DTO.Features.Users
{
    public class UserCartDto
    {
        public ProductListDto Product { get; set; } = default!;
        public int CartProductQuantity { get; set; }
    }
}
