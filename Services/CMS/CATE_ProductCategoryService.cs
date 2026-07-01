using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.CATE_ProductCategories;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Services.CMS
{
    public interface ICATE_ProductCategoryService
    {
        Task<CATE_ProductCategory> CreateWithFileAsync(CATE_ProductCategoryCreateWithFileRequestDTO request, CancellationToken cancellationToken = default);
        Task<CATE_ProductCategory?> UpdateWithFileAsync(CATE_ProductCategoryUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class CATE_ProductCategoryService : ICATE_ProductCategoryService
    {
        private readonly IBaseRepository<CATE_ProductCategory> _baseRepository;
        private readonly IUploadService _uploadService;

        public CATE_ProductCategoryService(
            IBaseRepository<CATE_ProductCategory> baseRepository,
            IUploadService uploadService)
        {
            _baseRepository = baseRepository;
            _uploadService = uploadService;
        }

        public async Task<CATE_ProductCategory> CreateWithFileAsync(CATE_ProductCategoryCreateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var menuIcon = await UploadSinglePathAsync(request.menuIconFile, cancellationToken);
            var avatarIcon = await UploadSinglePathAsync(request.avatarIconFile, cancellationToken);
            var background = await UploadSinglePathAsync(request.backgroundFile, cancellationToken);
            var gallery = await UploadMultiplePathsAsync(request.galleryFiles, cancellationToken);

            var entity = new CATE_ProductCategory
            {
                Name = request.Name,
                Url = request.Url,
                cfProductCategoryType = request.cfProductCategoryType,
                ParentId = request.ParentId,
                pathMenuIcon = menuIcon,
                pathAvatarIcon = avatarIcon,
                pathBackground = background,
                pathGalleryArray = gallery.Count > 0 ? JsonConvert.SerializeObject(gallery) : null
            };

            return await _baseRepository.CreateAsync(entity);
        }

        public async Task<CATE_ProductCategory?> UpdateWithFileAsync(CATE_ProductCategoryUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _baseRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

            existing.Name = request.Name ?? existing.Name;
            existing.Url = request.Url ?? existing.Url;
            existing.cfProductCategoryType = request.cfProductCategoryType ?? existing.cfProductCategoryType;
            existing.ParentId = request.ParentId ?? existing.ParentId;

            var newerMenuIcon = await UploadSinglePathAsync(request.newerMenuIcon, cancellationToken);
            if (!string.IsNullOrWhiteSpace(newerMenuIcon))
            {
                existing.pathMenuIcon = newerMenuIcon;
            }

            var newerAvatarIcon = await UploadSinglePathAsync(request.newerAvatarIcon, cancellationToken);
            if (!string.IsNullOrWhiteSpace(newerAvatarIcon))
            {
                existing.pathAvatarIcon = newerAvatarIcon;
            }

            var newerBackground = await UploadSinglePathAsync(request.newerBackground, cancellationToken);
            if (!string.IsNullOrWhiteSpace(newerBackground))
            {
                existing.pathBackground = newerBackground;
            }

            var currentGallery = request.currentGalleryArray?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList() ?? new List<string>();

            var newerGallery = await UploadMultiplePathsAsync(request.newerGallery, cancellationToken);
            currentGallery.AddRange(newerGallery);
            existing.pathGalleryArray = currentGallery.Count > 0 ? JsonConvert.SerializeObject(currentGallery) : null;

            return await _baseRepository.UpdateAsync(existing);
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

