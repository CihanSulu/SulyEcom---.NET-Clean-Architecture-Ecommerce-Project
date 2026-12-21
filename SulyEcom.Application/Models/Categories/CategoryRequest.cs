using Microsoft.AspNetCore.Http;

namespace SulyEcom.Application.Models.Categories;
public record CategoryRequest(string CategoryName, string CategorySlug, int? CategoryParentID, IFormFile? CoverFile);
