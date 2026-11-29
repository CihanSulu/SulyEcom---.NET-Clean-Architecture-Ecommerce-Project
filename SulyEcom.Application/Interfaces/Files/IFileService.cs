using SulyEcom.Application.Models.Files;

namespace SulyEcom.Application.Interfaces.Files
{
    public interface IFileService
    {
        Task<string> UploadAsync(FileUploadItem file,string folder,CancellationToken cancellationToken);

        Task<IReadOnlyList<string>> UploadManyAsync(IEnumerable<FileUploadItem> files,string folder,CancellationToken cancellationToken);

        Task DeleteAsync(string filePath,CancellationToken cancellationToken);
    }
}
