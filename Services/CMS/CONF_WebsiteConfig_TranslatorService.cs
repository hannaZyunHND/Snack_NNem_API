using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfig_Translators;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Services.CMS
{
    public interface ICONF_WebsiteConfig_TranslatorService
    {
        Task<CONF_WebsiteConfig_Translator?> UpdateWithFileAsync(CONF_WebsiteConfig_TranslatorUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class CONF_WebsiteConfig_TranslatorService : ICONF_WebsiteConfig_TranslatorService
    {
        private readonly IBaseRepository<CONF_WebsiteConfig_Translator> _baseRepository;
        private readonly IUploadService _uploadService;

        public CONF_WebsiteConfig_TranslatorService(
            IBaseRepository<CONF_WebsiteConfig_Translator> baseRepository,
            IUploadService uploadService)
        {
            _baseRepository = baseRepository;
            _uploadService = uploadService;
        }

        public async Task<CONF_WebsiteConfig_Translator?> UpdateWithFileAsync(CONF_WebsiteConfig_TranslatorUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _baseRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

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

            var current = request.currentGalleryArray?
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x.Trim())
                .ToList() ?? new List<string>();

            current.AddRange(uploadedPaths);

            existing.WebsiteConfigId = request.WebsiteConfigId ?? existing.WebsiteConfigId;
            existing.LanguageId = request.LanguageId ?? existing.LanguageId;
            existing.TranslateValue = request.TranslateValue ?? existing.TranslateValue;
            existing.pathGalleryArray = current.Count > 0 ? JsonConvert.SerializeObject(current) : null;

            return await _baseRepository.UpdateAsync(existing);
        }
    }
}

