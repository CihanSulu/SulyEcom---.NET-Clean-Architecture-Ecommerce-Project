using Microsoft.AspNetCore.Http;

namespace SulyEcom.Application.Models.Products;
public record ProductImageRequest(List<IFormFile> ImageFiles);
