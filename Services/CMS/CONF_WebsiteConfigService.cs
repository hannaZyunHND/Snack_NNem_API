using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfigs;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Services.CMS
{
    public interface ICONF_WebsiteConfigService
    {
        Task<CONF_WebsiteConfig> CreateWithFileAsync(CONF_WebsiteConfigCreateWithFileRequestDTO request, CancellationToken cancellationToken = default);
        Task<CONF_WebsiteConfig> UpdateWithFileAsync(CONF_WebsiteConfigUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class CONF_WebsiteConfigService : ICONF_WebsiteConfigService
    {
        private readonly IBaseRepository<CONF_WebsiteConfig> _baseRepository;
        private readonly IUploadService _uploadService;

        public CONF_WebsiteConfigService(
            IBaseRepository<CONF_WebsiteConfig> baseRepository,
            IUploadService uploadService)
        {
            _baseRepository = baseRepository;
            _uploadService = uploadService;
        }

        public async Task<CONF_WebsiteConfig> CreateWithFileAsync(CONF_WebsiteConfigCreateWithFileRequestDTO request, CancellationToken cancellationToken = default)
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

            var entity = new CONF_WebsiteConfig
            {
                cfPage = request.cfPage,
                cfConfigType = request.cfConfigType,
                ConfigName = request.ConfigName,
                ConfigDescription = request.ConfigDescription,
                ConfigKey = request.ConfigKey,
                ConfigValue = request.ConfigValue,
                IsActive = request.IsActive,
                IsUseForAllLanguage = request.IsUseForAllLanguage,
                pathGalleryArray = uploadedPaths.Count > 0 ? JsonConvert.SerializeObject(uploadedPaths) : null
            };

            return await _baseRepository.CreateAsync(entity);
        }

        public async Task<CONF_WebsiteConfig> UpdateWithFileAsync(CONF_WebsiteConfigUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _baseRepository.GetByIdAsync(request.Id);
            if (existing == null)
            {
                return null;
            }

            // Upload ảnh mới (nếu có)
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

            // Gộp ảnh cũ user giữ lại + ảnh mới upload
            var current = request.currentGalleryArray?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList()
                         ?? new List<string>();

            current.AddRange(uploadedPaths);

            existing.cfPage = request.cfPage ?? existing.cfPage;
            existing.cfConfigType = request.cfConfigType ?? existing.cfConfigType;
            existing.ConfigName = request.ConfigName ?? existing.ConfigName;
            existing.ConfigDescription = request.ConfigDescription ?? existing.ConfigDescription;
            existing.ConfigKey = request.ConfigKey ?? existing.ConfigKey;
            existing.ConfigValue = request.ConfigValue ?? existing.ConfigValue;
            existing.IsActive = request.IsActive ?? existing.IsActive;
            existing.IsUseForAllLanguage = request.IsUseForAllLanguage ?? existing.IsUseForAllLanguage;
            existing.pathGalleryArray = current.Count > 0 ? JsonConvert.SerializeObject(current) : null;

            return await _baseRepository.UpdateAsync(existing);
        }
    }
}

