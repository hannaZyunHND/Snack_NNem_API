using Newtonsoft.Json;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.DTOs.CMS.PROD_Products;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IPROD_ProductService
    {
        Task<PROD_ProductWithCategoryIdsResponseDTO> CreateWithFileAndListCategoryAsync(PROD_ProductCreateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default);
        Task<PROD_ProductWithCategoryIdsResponseDTO?> UpdateWithFileAndListCategoryAsync(PROD_ProductUpdateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default);
        Task<PROD_ProductWithCategoryIdsResponseDTO?> GetByIdWithListCategoryAsync(int id);
        Task<PROD_ProductCloneResponseDTO?> CloneAsync(int id);
    }

    public class PROD_ProductService : IPROD_ProductService
    {
        private readonly IBaseRepository<PROD_Product> _productRepository;
        private readonly IBaseRepository<PRO_ProductInCategory> _productInCategoryRepository;
        private readonly IBaseRepository<PRO_Product_Translator> _productTranslatorRepository;
        private readonly IUploadService _uploadService;

        public PROD_ProductService(
            IBaseRepository<PROD_Product> productRepository,
            IBaseRepository<PRO_ProductInCategory> productInCategoryRepository,
            IBaseRepository<PRO_Product_Translator> productTranslatorRepository,
            IUploadService uploadService)
        {
            _productRepository = productRepository;
            _productInCategoryRepository = productInCategoryRepository;
            _productTranslatorRepository = productTranslatorRepository;
            _uploadService = uploadService;
        }

        public async Task<PROD_ProductWithCategoryIdsResponseDTO> CreateWithFileAndListCategoryAsync(PROD_ProductCreateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default)
        {
            var avatar = await UploadSinglePathAsync(request.avatarFile, cancellationToken);
            var gallery = await UploadMultiplePathsAsync(request.galleryFiles, cancellationToken);

            var entity = new PROD_Product
            {
                Name = request.Name,
                Url = request.Url,
                cfProductType = request.cfProductType,
                DefaultPrice = request.DefaultPrice,
                DiscountPrice = request.DiscountPrice,
                PriceAsCustomerPoint = request.PriceAsCustomerPoint,
                Unit = request.Unit,
                NumberOfStock = request.NumberOfStock,
                IsActive = request.IsActive,
                ParentId = request.ParentId,
                pathAvatar = avatar,
                pathGalleryArray = gallery.Count > 0 ? JsonConvert.SerializeObject(gallery) : null
            };

            var created = await _productRepository.CreateAsync(entity);
            var categoryIds = request.CategoryIds?.Distinct().ToList() ?? new List<int>();
            await ReplaceProductCategoriesAsync(created.Id, categoryIds);

            return new PROD_ProductWithCategoryIdsResponseDTO
            {
                Product = created,
                CategoryIds = categoryIds
            };
        }

        public async Task<PROD_ProductWithCategoryIdsResponseDTO?> UpdateWithFileAndListCategoryAsync(PROD_ProductUpdateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _productRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

            existing.Name = request.Name ?? existing.Name;
            existing.Url = request.Url ?? existing.Url;
            existing.cfProductType = request.cfProductType ?? existing.cfProductType;
            existing.DefaultPrice = request.DefaultPrice ?? existing.DefaultPrice;
            existing.DiscountPrice = request.DiscountPrice ?? existing.DiscountPrice;
            existing.PriceAsCustomerPoint = request.PriceAsCustomerPoint ?? existing.PriceAsCustomerPoint;
            existing.Unit = request.Unit ?? existing.Unit;
            existing.NumberOfStock = request.NumberOfStock ?? existing.NumberOfStock;
            existing.IsActive = request.IsActive ?? existing.IsActive;
            existing.ParentId = request.ParentId ?? existing.ParentId;

            var newerAvatar = await UploadSinglePathAsync(request.newerAvatar, cancellationToken);
            if (!string.IsNullOrWhiteSpace(newerAvatar))
            {
                existing.pathAvatar = newerAvatar;
            }

            var currentGallery = request.currentGalleryArray?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList() ?? new List<string>();
            var newerGallery = await UploadMultiplePathsAsync(request.newerGallery, cancellationToken);
            currentGallery.AddRange(newerGallery);
            existing.pathGalleryArray = currentGallery.Count > 0 ? JsonConvert.SerializeObject(currentGallery) : null;

            var updated = await _productRepository.UpdateAsync(existing);
            var categoryIds = request.CategoryIds?.Distinct().ToList() ?? new List<int>();
            await ReplaceProductCategoriesAsync(updated.Id, categoryIds);

            return new PROD_ProductWithCategoryIdsResponseDTO
            {
                Product = updated,
                CategoryIds = categoryIds
            };
        }

        public async Task<PROD_ProductWithCategoryIdsResponseDTO?> GetByIdWithListCategoryAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null) return null;

            var categoryIds = await _productInCategoryRepository.GetQueryable()
                .Where(x => x.ProductId == id)
                .Select(x => x.CategoryId)
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToListAsync();

            return new PROD_ProductWithCategoryIdsResponseDTO
            {
                Product = product,
                CategoryIds = categoryIds
            };
        }

        public async Task<PROD_ProductCloneResponseDTO?> CloneAsync(int id)
        {
            var existing = await _productRepository.GetByIdAsync(id);
            if (existing == null) return null;

            var n = Random.Shared.Next(1, 11);
            var suffix = $" (clone {n})";

            var cloned = new PROD_Product
            {
                Name = (existing.Name ?? string.Empty) + suffix,
                Url = string.IsNullOrWhiteSpace(existing.Url) ? null : $"{existing.Url}-clone-{n}",
                pathAvatar = existing.pathAvatar,
                pathGalleryArray = existing.pathGalleryArray,
                cfProductType = existing.cfProductType,
                DefaultPrice = existing.DefaultPrice,
                DiscountPrice = existing.DiscountPrice,
                PriceAsCustomerPoint = existing.PriceAsCustomerPoint,
                Unit = existing.Unit,
                NumberOfStock = existing.NumberOfStock,
                IsActive = existing.IsActive,
                ParentId = existing.ParentId,
                ISO_Code = existing.ISO_Code,
                ExtraPropertyJson = existing.ExtraPropertyJson
            };

            var created = await _productRepository.CreateAsync(cloned);

            var translators = await _productTranslatorRepository.GetQueryable()
                .Where(t => t.ProductId == id)
                .ToListAsync();

            var clonedTranslators = translators.Select(t => new PRO_Product_Translator
            {
                ProductId = created.Id,
                LanguageId = t.LanguageId,
                HeadingTitle = (t.HeadingTitle ?? existing.Name ?? string.Empty) + suffix,
                Unit = t.Unit,
                Description = t.Description,
                ContentBody = t.ContentBody,
                TableOfContent = t.TableOfContent,
                IngredientArray = t.IngredientArray,
                DesignBlockArray = t.DesignBlockArray,
                seoTitle = t.seoTitle,
                seoDescription = t.seoDescription,
                seoKeyword = t.seoKeyword,
                seoAuthorId = t.seoAuthorId,
                seoSchema = t.seoSchema,
                ISO_Code = t.ISO_Code,
                ExtraPropertyJson = t.ExtraPropertyJson
            }).ToList();

            if (clonedTranslators.Count > 0)
            {
                await _productTranslatorRepository.CreateMultipleAsync(clonedTranslators);
            }

            return new PROD_ProductCloneResponseDTO
            {
                Product = created,
                Translators = clonedTranslators
            };
        }

        private async Task ReplaceProductCategoriesAsync(int productId, List<int> categoryIds)
        {
            var oldRows = await _productInCategoryRepository.GetQueryable()
                .Where(x => x.ProductId == productId)
                .ToListAsync();

            if (oldRows.Count > 0)
            {
                await _productInCategoryRepository.HardDeleteMultipleAsync(oldRows);
            }

            if (categoryIds.Count == 0) return;

            var newRows = categoryIds.Select((categoryId, index) => new PRO_ProductInCategory
            {
                ProductId = productId,
                CategoryId = categoryId,
                IsMainCategory = index == 0
            }).ToList();

            await _productInCategoryRepository.CreateMultipleAsync(newRows);
        }

        private async Task<string?> UploadSinglePathAsync(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file == null) return null;
            var uploadResult = await _uploadService.UploadSingleAsync(file, cancellationToken);
            if (uploadResult.Success && !string.IsNullOrWhiteSpace(uploadResult.Data?.ImageUrl))
            {
                return uploadResult.Data.ImageUrl!.Trim();
            }
            return null;
        }

        private async Task<List<string>> UploadMultiplePathsAsync(List<IFormFile>? files, CancellationToken cancellationToken)
        {
            if (files == null || files.Count == 0) return new List<string>();
            var uploadResult = await _uploadService.UploadMultipleAsync(files, cancellationToken);
            if (!uploadResult.Success || uploadResult.Data?.Items == null) return new List<string>();

            return uploadResult.Data.Items
                .Where(x => x != null && x.Success && !string.IsNullOrWhiteSpace(x.ImageUrl))
                .Select(x => x.ImageUrl!.Trim())
                .ToList();
        }
    }
}

