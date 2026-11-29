using Microsoft.AspNetCore.Hosting;
using SulyEcom.Application.Interfaces.Files;
using SulyEcom.Application.Models.Files;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace SulyEcom.Persistence.Files
{
    public class FileService : IFileService
    {
        private const long MaxFileSize = 10 * 1024 * 1024;

        private readonly string _rootPath;

        private static readonly Dictionary<string, string> AllowedExtensions = new()
        {
            { ".jpg", "image/jpeg" },
            { ".jpeg", "image/jpeg" },
            { ".png", "image/png" },
            { ".webp", "image/webp" },
            { ".gif", "image/gif" },
            { ".ico", "image/x-icon" }
        };

        public FileService(IWebHostEnvironment environment)
        {
            _rootPath = Path.GetFullPath(
                Path.Combine(
                    environment.ContentRootPath,
                    "wwwroot",
                    "uploads"
                )
            );
        }

        public async Task<string> UploadAsync(
            FileUploadItem file,
            string folder,
            CancellationToken cancellationToken)
        {
            var paths = await UploadManyAsync(
                new[] { file },
                folder,
                cancellationToken
            );

            return paths[0];
        }

        public async Task<IReadOnlyList<string>> UploadManyAsync(
            IEnumerable<FileUploadItem> files,
            string folder,
            CancellationToken cancellationToken)
        {
            var fileList = files.ToList();

            if (fileList.Count == 0)
                return Array.Empty<string>();

            var folderPath = GetSafeFolderPath(folder);

            // Bütün dosyaları kaydetmeden önce doğrula.
            foreach (var file in fileList)
            {
                cancellationToken.ThrowIfCancellationRequested();

                ValidateFile(file);
            }

            Directory.CreateDirectory(folderPath);

            var uploadedPaths = new List<string>();

            try
            {
                foreach (var file in fileList)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var extension = Path.GetExtension(file.FileName)
                        .ToLowerInvariant();

                    var fileNameWithoutExtension =
                        Path.GetFileNameWithoutExtension(file.FileName);

                    var slug = GenerateSlug(fileNameWithoutExtension);

                    if (string.IsNullOrWhiteSpace(slug))
                        throw new InvalidOperationException(
                            "Invalid file name."
                        );

                    var fileName = $"{slug}{extension}";

                    var fullPath = await SaveFileAsync(
                        file.FileStream,
                        folderPath,
                        fileName,
                        extension,
                        cancellationToken
                    );

                    var relativePath = Path.GetRelativePath(
                        Path.Combine(_rootPath, ".."),
                        fullPath
                    ).Replace("\\", "/");

                    uploadedPaths.Add(relativePath);
                }

                return uploadedPaths;
            }
            catch
            {
                // İşlem başarısızsa bu işlemde yüklenen dosyaları temizle.
                foreach (var path in uploadedPaths)
                {
                    try
                    {
                        var fullPath = Path.GetFullPath(
                            Path.Combine(
                                Path.GetDirectoryName(_rootPath)!,
                                path.Replace(
                                    "/",
                                    Path.DirectorySeparatorChar.ToString()
                                )
                            )
                        );

                        if (IsInsideRoot(fullPath) && File.Exists(fullPath))
                            File.Delete(fullPath);
                    }
                    catch
                    {
                        // Cleanup hatası ana hatayı gölgelememeli.
                    }
                }

                throw;
            }
        }

        private void ValidateFile(FileUploadItem file)
        {
            if (file == null)
                throw new ArgumentException("File cannot be null.");

            if (string.IsNullOrWhiteSpace(file.FileName))
                throw new ArgumentException("File name cannot be empty.");

            if (file.FileStream == null || !file.FileStream.CanRead)
                throw new InvalidOperationException(
                    "File stream is not readable."
                );

            if (!file.FileStream.CanSeek)
                throw new InvalidOperationException(
                    "File stream must support seeking."
                );

            if (file.FileStream.Length == 0)
                throw new InvalidOperationException(
                    "Empty files cannot be uploaded."
                );

            if (file.FileStream.Length > MaxFileSize)
                throw new InvalidOperationException(
                    "Maximum file size is 10 MB."
                );

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            if (!AllowedExtensions.ContainsKey(extension))
                throw new InvalidOperationException(
                    "Only JPG, JPEG, PNG, WEBP, GIF and ICO files are allowed."
                );

            var originalPosition = file.FileStream.Position;

            try
            {
                var header = new byte[12];

                file.FileStream.Position = 0;

                var bytesRead = file.FileStream.Read(
                    header,
                    0,
                    header.Length
                );

                if (!IsValidImage(header, bytesRead, extension))
                    throw new InvalidOperationException(
                        "File content does not match its extension."
                    );
            }
            finally
            {
                file.FileStream.Position = originalPosition;
            }
        }

        private bool IsValidImage(
            byte[] header,
            int length,
            string extension)
        {
            if (length < 4)
                return false;

            return extension switch
            {
                ".jpg" or ".jpeg" =>
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF,

                ".png" =>
                    header[0] == 0x89 &&
                    header[1] == 0x50 &&
                    header[2] == 0x4E &&
                    header[3] == 0x47 &&
                    length >= 8 &&
                    header[4] == 0x0D &&
                    header[5] == 0x0A &&
                    header[6] == 0x1A &&
                    header[7] == 0x0A,

                ".webp" =>
                    length >= 12 &&
                    header[0] == 0x52 &&
                    header[1] == 0x49 &&
                    header[2] == 0x46 &&
                    header[3] == 0x46 &&
                    header[8] == 0x57 &&
                    header[9] == 0x45 &&
                    header[10] == 0x42 &&
                    header[11] == 0x50,

                ".gif" =>
                    length >= 6 &&
                    Encoding.ASCII.GetString(header, 0, 6)
                        is "GIF87a" or "GIF89a",

                ".ico" =>
                    header[0] == 0x00 &&
                    header[1] == 0x00 &&
                    header[2] == 0x01 &&
                    header[3] == 0x00,

                _ => false
            };
        }

        private async Task<string> SaveFileAsync(
            Stream fileStream,
            string folderPath,
            string fileName,
            string extension,
            CancellationToken cancellationToken)
        {
            var name = Path.GetFileNameWithoutExtension(fileName);
            var currentFileName = fileName;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var fullPath = Path.Combine(
                    folderPath,
                    currentFileName
                );

                try
                {
                    await using var destinationStream = new FileStream(
                        fullPath,
                        FileMode.CreateNew,
                        FileAccess.Write,
                        FileShare.None,
                        81920,
                        FileOptions.Asynchronous
                    );

                    try
                    {
                        await CopyWithSizeLimitAsync(
                            fileStream,
                            destinationStream,
                            cancellationToken
                        );
                    }
                    catch
                    {
                        // Yarım kalan dosyayı temizle.
                        destinationStream.Close();

                        if (File.Exists(fullPath))
                            File.Delete(fullPath);

                        throw;
                    }

                    return fullPath;
                }
                catch (IOException) when (File.Exists(fullPath))
                {
                    var timestamp = DateTime.UtcNow.ToString(
                        "yyyyMMddHHmmssfff"
                    );

                    currentFileName = $"{name}-{timestamp}{extension}";

                    var counter = 1;

                    while (File.Exists(
                        Path.Combine(folderPath, currentFileName)))
                    {
                        currentFileName =
                            $"{name}-{timestamp}-{counter++}{extension}";
                    }
                }
            }
        }

        private async Task CopyWithSizeLimitAsync(
            Stream source,
            Stream destination,
            CancellationToken cancellationToken)
        {
            var buffer = new byte[81920];
            long totalBytes = 0;

            source.Position = 0;

            int bytesRead;

            while ((bytesRead = await source.ReadAsync(
                buffer.AsMemory(),
                cancellationToken)) > 0)
            {
                totalBytes += bytesRead;

                if (totalBytes > MaxFileSize)
                    throw new InvalidOperationException(
                        "Maximum file size is 10 MB."
                    );

                await destination.WriteAsync(
                    buffer.AsMemory(0, bytesRead),
                    cancellationToken
                );
            }
        }

        private string GenerateSlug(string value)
        {
            value = value.ToLowerInvariant()
                .Replace("ı", "i")
                .Replace("ğ", "g")
                .Replace("ü", "u")
                .Replace("ş", "s")
                .Replace("ö", "o")
                .Replace("ç", "c");

            value = value.Normalize(NormalizationForm.FormD);

            var builder = new StringBuilder();

            foreach (var character in value)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(character) !=
                    UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(character);
                }
            }

            value = builder.ToString().Normalize(
                NormalizationForm.FormC
            );

            value = Regex.Replace(value, @"[^a-z0-9]+", "-");

            return value.Trim('-');
        }

        private string GetSafeFolderPath(string folder)
        {
            if (string.IsNullOrWhiteSpace(folder))
                throw new ArgumentException("Folder cannot be empty.");

            var fullPath = Path.GetFullPath(
                Path.Combine(_rootPath, folder)
            );

            if (!IsInsideRoot(fullPath))
                throw new InvalidOperationException(
                    "Invalid folder path."
                );

            return fullPath;
        }

        private bool IsInsideRoot(string fullPath)
        {
            var root = _rootPath.TrimEnd(
                Path.DirectorySeparatorChar
            ) + Path.DirectorySeparatorChar;

            return fullPath.StartsWith(
                root,
                StringComparison.OrdinalIgnoreCase
            );
        }

        public Task DeleteAsync(string filePath,CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            var normalizedRelativePath = filePath
                .TrimStart('/', '\\')
                .Replace('/', Path.DirectorySeparatorChar)
                .Replace('\\', Path.DirectorySeparatorChar);

            const string uploadsPrefix = "uploads";
            var uploadsPrefixWithSep = uploadsPrefix + Path.DirectorySeparatorChar;

            if (normalizedRelativePath.StartsWith(uploadsPrefixWithSep, StringComparison.OrdinalIgnoreCase))
            {
                normalizedRelativePath = normalizedRelativePath[uploadsPrefixWithSep.Length..];
            }

            var fullPath = Path.GetFullPath(
                Path.Combine(_rootPath, normalizedRelativePath)
            );

            if (!IsInsideRoot(fullPath))
                throw new InvalidOperationException("Invalid file path.");

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }
    }
}
