using SulyEcom.Domain.Enums.Comments;

namespace SulyEcom.Application.Models.Products;
public record ProductCommentRequest(string CommentName, string CommentSurname, ProductCommentStarEnum CommentStar, string CommentContent);

