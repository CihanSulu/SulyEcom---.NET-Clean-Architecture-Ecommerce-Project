using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Products;

namespace SulyEcom.Application.DTO.Features.Users
{
    public class UserWishListDto
    {
        public PagedResult<ProductListDto> Product { get; set; } = default!;
    }
}
