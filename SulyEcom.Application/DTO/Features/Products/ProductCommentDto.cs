using SulyEcom.Application.DTO.Base;
using SulyEcom.Domain.Enums.Comments;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Application.DTO.Features.Products
{
    public class ProductCommentDto : IBaseDTO
    {
        public int CommentID { get; set; }
        public int CommentProductID { get; set; }
        public string CommentName { get; set; } = default!;
        public string CommentSurname { get; set; } = default!;
        public ProductCommentStarEnum CommentStar { get; set; }
        public string CommentContent { get; set; } = default!;
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
