using SulyEcom.Domain.Enums.Comments;
using SulyEcom.Domain.Interfaces;

namespace SulyEcom.Domain.Entities.Products
{
    public class ProductComment : IBaseEntity
    {
        public int CommentID { get; set; }
        public Product Product { get; set; } = default!;
        public int CommentProductID { get; set; }
        public string CommentName { get; set; } = default!;
        public string CommentSurname { get; set; } = default!;
        public ProductCommentStarEnum CommentStar { get; set; }
        public string CommentContent { get; set; } = default!;
        public bool CommentApproved { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
