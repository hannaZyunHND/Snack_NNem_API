using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.FAB_FoodMenus;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.FAB_FoodMenus;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IFAB_FoodMenuService
    {
        Task<FAB_FoodMenu> CreateWithFileAsync(FAB_FoodMenuCreateWithFileRequestDTO request, CancellationToken cancellationToken = default);
        Task<FAB_FoodMenu?> UpdateWithFileAsync(FAB_FoodMenuUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class FAB_FoodMenuService : IFAB_FoodMenuService
    {
        private readonly IFAB_FoodMenuRepository _foodMenuRepository;
        private readonly IUploadService _uploadService;

        public FAB_FoodMenuService(IFAB_FoodMenuRepository foodMenuRepository, IUploadService uploadService)
        {
            _foodMenuRepository = foodMenuRepository;
            _uploadService = uploadService;
        }

        public async Task<FAB_FoodMenu> CreateWithFileAsync(FAB_FoodMenuCreateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var uploadedPaths = new List<string>();
            if (request.galleryFiles != null && request.galleryFiles.Count > 0)
            {
                var uploadResult = await _uploadService.UploadMultipleAsync(request.galleryFiles, cancellationToken);
                if (uploadResult.Success && uploadResult.Data?.Items != null)
                {
                    uploadedPaths = uploadResult.Data.Items
                        .Where(x => x != null && x.Success && !string.IsNullOrWhiteSpace(x.ImageUrl))
                        .Select(x => x.ImageUrl!.Trim())
                        .ToList();
                }
            }

            var entity = new FAB_FoodMenu
            {
                Name = request.Name,
                Url = request.Url,
                IsShowHomePage = request.IsShowHomePage,
                cfFoodMenuGroup = request.cfFoodMenuGroup,
                cfFoodMenuPosition = request.cfFoodMenuPosition,
                cfFoodMenuGalleryPositionInMenuPage = request.cfFoodMenuGalleryPositionInMenuPage,
                pathGalleryArray = uploadedPaths.Count > 0 ? JsonConvert.SerializeObject(uploadedPaths) : null
            };

            return await _foodMenuRepository.CreateAsync(entity);
        }

        public async Task<FAB_FoodMenu?> UpdateWithFileAsync(FAB_FoodMenuUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _foodMenuRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

            var uploadedPaths = new List<string>();
            if (request.newerGallery != null && request.newerGallery.Count > 0)
            {
                var uploadResult = await _uploadService.UploadMultipleAsync(request.newerGallery, cancellationToken);
                if (uploadResult.Success && uploadResult.Data?.Items != null)
                {
                    uploadedPaths = uploadResult.Data.Items
                        .Where(x => x != null && x.Success && !string.IsNullOrWhiteSpace(x.ImageUrl))
                        .Select(x => x.ImageUrl!.Trim())
                        .ToList();
                }
            }

            var current = request.currentGalleryArray?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList() ?? new List<string>();
            current.AddRange(uploadedPaths);

            existing.Name = request.Name ?? existing.Name;
            existing.Url = request.Url ?? existing.Url;
            existing.IsShowHomePage = request.IsShowHomePage ?? existing.IsShowHomePage;
            existing.cfFoodMenuGroup = request.cfFoodMenuGroup ?? existing.cfFoodMenuGroup;
            existing.cfFoodMenuPosition = request.cfFoodMenuPosition ?? existing.cfFoodMenuPosition;
            existing.cfFoodMenuGalleryPositionInMenuPage = request.cfFoodMenuGalleryPositionInMenuPage ?? existing.cfFoodMenuGalleryPositionInMenuPage;
            existing.pathGalleryArray = current.Count > 0 ? JsonConvert.SerializeObject(current) : null;

            return await _foodMenuRepository.UpdateAsync(existing);
        }
    }
}
