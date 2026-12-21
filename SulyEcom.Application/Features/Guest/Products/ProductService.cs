using AutoMapper;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Products;
using SulyEcom.Application.Extensions;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Cache;
using SulyEcom.Application.Interfaces.Features.Guest.Products;
using SulyEcom.Application.Interfaces.Files;
using SulyEcom.Application.Interfaces.Repositories.Categories;
using SulyEcom.Application.Interfaces.Repositories.Products;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.Files;
using SulyEcom.Application.Models.Products;
using SulyEcom.Domain.Constants;
using SulyEcom.Domain.Entities.Products;
using SulyEcom.Domain.Enums.Coupons;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Products
{
    public class ProductService(
        IProductRepository _ProductRepository,
        IProductCommentRepository _ProductCommentRepository,
        IProductCategoryRepository _ProductCategoryRepository,
        IProductDiscountRepository _ProductDiscountRepository,
        IProductImageRepository _ProductImageRepository,
        ICategoryRepository _CategoryRepository,
        IImageService _ImageService,
        IFileService _FileService,
        IMapper _Mapper,
        IUnitOfWork _UnitOfWork,
        IMemoryCacheService _Cache
        ) : IProductService
    {
        public async Task<IBaseResult> GetProductsAsync(PaginationParams Query)
        {
            var CacheKey = $"products:p-{Query.Page}-ps-{Query.PageSize}-o-{Query.OrderBy}-f-{Query.Filter}";
            if (_Cache.TryGetValue(CacheKey, out PagedResult<ProductListDto>? CachedProducts) && CachedProducts is not null)
                return BaseResult<PagedResult<ProductListDto>>.Success(CachedProducts);

            var Products = await _ProductRepository.GetProductsAsync(Query);
            PagedResult<ProductListDto> ProductsDto = new PagedResult<ProductListDto>()
            {
                Page = Products!.Page,
                PageSize = Products.PageSize,   
                TotalItems = Products.TotalItems,
            };
            ProductsDto.Items = _Mapper.Map<List<ProductListDto>>(Products?.Items);

            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, ProductsDto, CacheOptions, CacheTags.Products);
            return BaseResult<PagedResult<ProductListDto>>.Success(ProductsDto);
        }

        public async Task<IBaseResult> GetProductDetailAsync(int Id)
        {
            var CacheKey = $"product:id-{Id}";
            if (_Cache.TryGetValue(CacheKey, out ProductDto? CachedProduct) && CachedProduct is not null)
                return BaseResult<ProductDto>.Success(CachedProduct);

            var Product = await _ProductRepository.GetProductDetailAsync(Id);
            if (Product is null) return BaseResult.Fail("Not Found", HttpStatusCode.NotFound);

            var ProductDto = _Mapper.Map<ProductDto>(Product);
            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, ProductDto, CacheOptions, CacheTags.Products);

            return BaseResult<ProductDto>.Success(ProductDto);
        }

        public async Task<IBaseResult> GetProductCommentsAsync(PaginationParams Query, int Id)
        {
            var CacheKey = $"product-comments:id-{Id}-p-{Query.Page}-ps-{Query.PageSize}-o-{Query.OrderBy}-f-{Query.Filter}";
            if (_Cache.TryGetValue(CacheKey, out PagedResult<ProductCommentDto>? CachedProductComments) && CachedProductComments is not null)
                return BaseResult<PagedResult<ProductCommentDto>>.Success(CachedProductComments);

            if(!await _ProductRepository.AnyAsync(_ =>_.ProductID == Id)) return BaseResult.Fail("Not Found", HttpStatusCode.NotFound);

            var Comments = await _ProductCommentRepository.GetAllAsync(Query,_ => _.CommentProductID == Id);
            PagedResult<ProductCommentDto> CommentsDto = new PagedResult<ProductCommentDto>()
            {
                Page = Comments!.Page,
                PageSize = Comments.PageSize,
                TotalItems = Comments.TotalItems,
            };
            CommentsDto.Items = _Mapper.Map<List<ProductCommentDto>>(Comments?.Items);

            var CacheOptions = new MemoryCacheEntryOptions().SetProductsCachePolicy();
            _Cache.Create(CacheKey, CommentsDto, CacheOptions, CacheTags.Products);         
            return BaseResult<PagedResult<ProductCommentDto>>.Success(CommentsDto);
        }

        public async Task<IBaseResult> CreateComment(ProductCommentRequest Request, int Id)
        {
            if(!await _ProductRepository.AnyAsync(_ => _.ProductID == Id)) return BaseResult.Fail("Not Found", HttpStatusCode.NotFound);
            var NewComment = _Mapper.Map<ProductComment>(Request);
            NewComment.CommentProductID = Id;
            await _ProductCommentRepository.AddAsync(NewComment);
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success("Yorumunuz başarıyla onaya gönderildi");
        }

        public async Task<IBaseResult> GetPendingCommentsAsync(PaginationParams Query)
        {
            var Comments = await _ProductCommentRepository.GetPendingCommentsAsync(Query);
            PagedResult<ProductCommentDto> CommentsDto = new PagedResult<ProductCommentDto>()
            {
                Items = _Mapper.Map<List<ProductCommentDto>>(Comments.Items),
                Page = Comments.Page,
                PageSize = Comments.PageSize,
                TotalItems = Comments.TotalItems,
            };
            return BaseResult<PagedResult<ProductCommentDto>>.Success(CommentsDto);
        }

        public async Task<IBaseResult> ApproveComment(int CommentID)
        {
            var Comment = await _ProductCommentRepository.GetCommentAsync(CommentID);
            if (Comment is null) return BaseResult.Fail("Yorum bulunamadı.", HttpStatusCode.NotFound);
            if (Comment.CommentApproved) return BaseResult.Fail("Yorum daha önce onaylanmış.", HttpStatusCode.BadRequest);

            Comment.CommentApproved = true;
            await _UnitOfWork.CommitAsync();
            await UpdateProductRate(Comment.CommentProductID);
            return BaseResult.Success("Yorum başarıyla onaylandı");
        }

        public async Task<IBaseResult> DeleteComment(int CommentID)
        {
            var Comment = await _ProductCommentRepository.GetCommentAsync(CommentID);
            if (Comment is null) return BaseResult.Fail("Yorum bulunamadı.", HttpStatusCode.NotFound);

            _ProductCommentRepository.Delete(Comment);
            await _UnitOfWork.CommitAsync();
            if (Comment.CommentApproved) await UpdateProductRate(Comment.CommentProductID);
            return BaseResult.Success("Yorum başarıyla silindi");
        }

        public async Task<IBaseResult> CreateProductAsync(ProductRequest Request)
        {
            var Error = await CheckProductAsync(Request);
            if (Error is not null) return BaseResult.Fail(Error, HttpStatusCode.BadRequest);

            var NewProduct = _Mapper.Map<Product>(Request);
            NewProduct.ProductCategories = Request.CategoryIDs.Distinct().Select(_ => new ProductCategory { ProductCategoryCategoryID = _ }).ToList();
            await _ProductRepository.AddAsync(NewProduct);
            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult<CreateProductResponse>.Success(new CreateProductResponse(NewProduct.ProductID), "Ürün başarıyla eklendi", HttpStatusCode.Created);
        }

        public async Task<IBaseResult> UpdateProductAsync(ProductRequest Request, int Id)
        {
            var Product = await _ProductRepository.GetByIdAsync(Id);
            if (Product is null) return BaseResult.Fail("Ürün bulunamadı.", HttpStatusCode.NotFound);

            var Error = await CheckProductAsync(Request, Id);
            if (Error is not null) return BaseResult.Fail(Error, HttpStatusCode.BadRequest);

            _Mapper.Map(Request, Product);

            var ProductCategories = await _ProductCategoryRepository.GetAllAsync(_ => _.ProductCategoryProductID == Id);
            foreach (var ProductCategory in ProductCategories.Where(_ => !Request.CategoryIDs.Contains(_.ProductCategoryCategoryID)))
                _ProductCategoryRepository.HardDelete(ProductCategory);
            foreach (var CategoryID in Request.CategoryIDs.Distinct().Where(id => !ProductCategories.Any(_ => _.ProductCategoryCategoryID == id)))
                await _ProductCategoryRepository.AddAsync(new ProductCategory { ProductCategoryProductID = Id, ProductCategoryCategoryID = CategoryID });

            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult.Success("Ürün başarıyla güncellendi");
        }

        public async Task<IBaseResult> DeleteProductAsync(int Id)
        {
            var Product = await _ProductRepository.GetByIdAsync(Id);
            if (Product is null) return BaseResult.Fail("Ürün bulunamadı.", HttpStatusCode.NotFound);

            _ProductRepository.Delete(Product);
            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult.Success("Ürün başarıyla silindi");
        }

        public async Task<IBaseResult> CreateDiscountAsync(ProductDiscountRequest Request, int Id)
        {
            var Product = await _ProductRepository.GetByIdAsync(Id);
            if (Product is null) return BaseResult.Fail("Ürün bulunamadı.", HttpStatusCode.NotFound);
            if (Request.ProductDiscountType == DiscountTypeEnum.Fixed && Request.ProductDiscountValue >= Product.ProductPrice)
                return BaseResult.Fail("İndirim tutarı ürün fiyatından küçük olmalıdır.", HttpStatusCode.BadRequest);

            var NewDiscount = _Mapper.Map<ProductDiscount>(Request);
            NewDiscount.ProductDiscountProductID = Id;
            await _ProductDiscountRepository.AddAsync(NewDiscount);
            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult.Success("İndirim başarıyla eklendi");
        }

        public async Task<IBaseResult> DeleteDiscountAsync(int Id, int DiscountID)
        {
            var Discount = _ProductDiscountRepository.Where(_ => _.ProductDiscountID == DiscountID && _.ProductDiscountProductID == Id);
            if (Discount is null) return BaseResult.Fail("İndirim bulunamadı.", HttpStatusCode.NotFound);

            _ProductDiscountRepository.Delete(Discount);
            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult.Success("İndirim başarıyla silindi");
        }

        public async Task<IBaseResult> CreateImagesAsync(ProductImageRequest Request, int Id, CancellationToken cancellationToken)
        {
            if (!await _ProductRepository.AnyAsync(_ => _.ProductID == Id)) return BaseResult.Fail("Ürün bulunamadı.", HttpStatusCode.NotFound);

            var files = new List<FileUploadItem>();
            try
            {
                foreach (var ImageFile in Request.ImageFiles)
                {
                    var Images = await _ImageService.CreateProductImagesAsync(ImageFile.OpenReadStream(), cancellationToken);
                    if (Images is null) return BaseResult.Fail($"{ImageFile.FileName} geçerli bir görsel değil. Sadece JPG, PNG ve WEBP yüklenebilir.", HttpStatusCode.BadRequest);
                    files.AddRange(Images);
                }

                var paths = await _FileService.UploadManyAsync(files, $"products/{Id}", cancellationToken);
                var ProductImages = await _ProductImageRepository.GetAllAsync(_ => _.ProductImageProductID == Id);
                var HasCover = ProductImages.Any(_ => _.ProductImageIsCover);
                var Ranking = ProductImages.Select(_ => _.ProductImageRanking).DefaultIfEmpty(0).Max();

                foreach (var path in paths.Chunk(4))
                {
                    await _ProductImageRepository.AddAsync(new ProductImage
                    {
                        ProductImageProductID = Id,
                        ProductImageOriginalPath = path[0],
                        ProductImageLargePath = path[1],
                        ProductImageMediumPath = path[2],
                        ProductImageThumbnailPath = path[3],
                        ProductImageIsCover = !HasCover,
                        ProductImageRanking = ++Ranking
                    });
                    HasCover = true;
                }

                await _UnitOfWork.CommitAsync();
                _Cache.RemoveByTag(CacheTags.Products);
                return BaseResult.Success("Ürün görselleri başarıyla eklendi");
            }
            finally
            {
                foreach (var file in files)
                    await file.FileStream.DisposeAsync();
            }
        }

        public async Task<IBaseResult> UpdateImageRankingAsync(UpdateProductImageRankingRequest Request, int Id)
        {
            var ProductImages = await _ProductImageRepository.GetAllAsync(_ => _.ProductImageProductID == Id);
            if (Request.ImageIDs.Count != ProductImages.Count || ProductImages.Any(_ => !Request.ImageIDs.Contains(_.ProductImageID)))
                return BaseResult.Fail("Sıralama listesi ürünün tüm görsellerini birer kez içermelidir.", HttpStatusCode.BadRequest);

            foreach (var ProductImage in ProductImages)
            {
                ProductImage.ProductImageRanking = Request.ImageIDs.IndexOf(ProductImage.ProductImageID) + 1;
                _ProductImageRepository.Update(ProductImage);
            }

            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult.Success("Görsel sıralaması başarıyla güncellendi");
        }

        public async Task<IBaseResult> UpdateCoverImageAsync(int Id, int ImageID)
        {
            var ProductImages = await _ProductImageRepository.GetAllAsync(_ => _.ProductImageProductID == Id);
            if (!ProductImages.Any(_ => _.ProductImageID == ImageID)) return BaseResult.Fail("Görsel bulunamadı.", HttpStatusCode.NotFound);

            foreach (var ProductImage in ProductImages)
            {
                ProductImage.ProductImageIsCover = ProductImage.ProductImageID == ImageID;
                _ProductImageRepository.Update(ProductImage);
            }

            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult.Success("Kapak görseli başarıyla güncellendi");
        }

        public async Task<IBaseResult> DeleteImageAsync(int Id, int ImageID)
        {
            var ProductImages = await _ProductImageRepository.GetAllAsync(_ => _.ProductImageProductID == Id);
            var ProductImage = ProductImages.FirstOrDefault(_ => _.ProductImageID == ImageID);
            if (ProductImage is null) return BaseResult.Fail("Görsel bulunamadı.", HttpStatusCode.NotFound);

            if (ProductImage.ProductImageIsCover)
            {
                ProductImage.ProductImageIsCover = false;
                var NewCover = ProductImages.Where(_ => _.ProductImageID != ImageID).OrderBy(_ => _.ProductImageRanking).FirstOrDefault();
                if (NewCover is not null)
                {
                    NewCover.ProductImageIsCover = true;
                    _ProductImageRepository.Update(NewCover);
                }
            }

            _ProductImageRepository.Delete(ProductImage);
            await _UnitOfWork.CommitAsync();
            _Cache.RemoveByTag(CacheTags.Products);
            return BaseResult.Success("Görsel başarıyla silindi");
        }

        private async Task<string?> CheckProductAsync(ProductRequest Request, int Id = 0)
        {
            if (await _ProductRepository.AnyAsync(_ => _.ProductSlug == Request.ProductSlug && _.ProductID != Id))
                return "Bu slug başka bir üründe kullanılıyor.";

            var CategoryIDs = Request.CategoryIDs.Distinct().ToList();
            if (await _CategoryRepository.CountAsync(_ => CategoryIDs.Contains(_.CategoryID)) != CategoryIDs.Count)
                return "Geçersiz kategori seçimi.";

            return null;
        }

        private async Task UpdateProductRate(int ProductID)
        {
            var Product = await _ProductRepository.GetByIdAsync(ProductID);
            if (Product is not null)
            {
                Product.ProductRate = await _ProductCommentRepository.GetAverageStarAsync(ProductID);
                await _UnitOfWork.CommitAsync();
            }
            _Cache.RemoveByTag(CacheTags.Products);
        }
    }
}
