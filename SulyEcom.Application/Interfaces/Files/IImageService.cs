using SulyEcom.Application.Models.Files;

namespace SulyEcom.Application.Interfaces.Files
{
    public interface IImageService
    {
        Task<List<FileUploadItem>?> CreateProductImagesAsync(Stream FileStream, CancellationToken cancellationToken);
    }
}
