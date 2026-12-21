using SkiaSharp;
using SulyEcom.Application.Interfaces.Files;
using SulyEcom.Application.Models.Files;

namespace SulyEcom.Persistence.Files
{
    public class ImageService : IImageService
    {
        private const long MaxPixels = 40_000_000;
        private static readonly int[] ProductImageSizes = [1200, 600, 200];

        public async Task<List<FileUploadItem>?> CreateProductImagesAsync(Stream FileStream, CancellationToken cancellationToken)
        {
            var Original = new MemoryStream();
            await FileStream.CopyToAsync(Original, cancellationToken);

            using var Data = SKData.CreateCopy(Original.ToArray());
            using var Codec = SKCodec.Create(Data);
            if (Codec is null) return null;

            var Extension = Codec.EncodedFormat switch
            {
                SKEncodedImageFormat.Jpeg => "jpg",
                SKEncodedImageFormat.Png => "png",
                SKEncodedImageFormat.Webp => "webp",
                _ => null
            };
            if (Extension is null || (long)Codec.Info.Width * Codec.Info.Height > MaxPixels) return null;

            var ImageInfo = new SKImageInfo(Codec.Info.Width, Codec.Info.Height, SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb());
            using var Bitmap = new SKBitmap(ImageInfo);
            if (Codec.GetPixels(ImageInfo, Bitmap.GetPixels()) != SKCodecResult.Success) return null;

            Bitmap.SetImmutable();
            using var ProductImage = SKImage.FromBitmap(Bitmap);

            var files = new List<FileUploadItem>
            {
                new FileUploadItem { FileName = $"{Guid.NewGuid():N}.{Extension}", FileStream = Original }
            };

            var Name = Guid.NewGuid().ToString("N");
            foreach (var Size in ProductImageSizes)
            {
                cancellationToken.ThrowIfCancellationRequested();
                files.Add(new FileUploadItem
                {
                    FileName = $"{Name}-{Size}.webp",
                    FileStream = Resize(ProductImage, Codec.EncodedOrigin, Size)
                });
            }

            return files;
        }

        private static Stream Resize(SKImage Source, SKEncodedOrigin Origin, int Size)
        {
            var IsRotated = Origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom;
            var Width = IsRotated ? Source.Height : Source.Width;
            var Height = IsRotated ? Source.Width : Source.Height;

            var Edge = Math.Min(Size, Math.Max(Width, Height));
            var Scale = (float)Edge / Math.Max(Width, Height);

            using var Surface = SKSurface.Create(new SKImageInfo(Edge, Edge, SKColorType.Rgba8888, SKAlphaType.Premul, SKColorSpace.CreateSrgb()));
            Surface.Canvas.Clear(SKColors.White);
            Surface.Canvas.Translate((Edge - Width * Scale) / 2, (Edge - Height * Scale) / 2);
            Surface.Canvas.Scale(Scale);
            Surface.Canvas.Concat(GetOriginMatrix(Origin, Width, Height));
            Surface.Canvas.DrawImage(Source, 0, 0, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

            using var Resized = Surface.Snapshot();
            using var Output = Resized.Encode(SKEncodedImageFormat.Webp, 80);
            return new MemoryStream(Output.ToArray());
        }

        private static SKMatrix GetOriginMatrix(SKEncodedOrigin Origin, int Width, int Height) => Origin switch
        {
            SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, Width, 0, 1, 0, 0, 0, 1),
            SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, Width, 0, -1, Height, 0, 0, 1),
            SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, Height, 0, 0, 1),
            SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightTop => new SKMatrix(0, -1, Width, 1, 0, 0, 0, 0, 1),
            SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, Width, -1, 0, Height, 0, 0, 1),
            SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, Height, 0, 0, 1),
            _ => SKMatrix.Identity
        };
    }
}
