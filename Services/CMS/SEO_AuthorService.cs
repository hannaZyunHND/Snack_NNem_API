using Snack_NNem_BE.DTOs.CMS.SEO_Authors;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Services.CMS
{
    public interface ISEO_AuthorService
    {
        Task<SEO_Author> CreateWithFileAsync(SEO_AuthorCreateWithFileRequestDTO request, CancellationToken cancellationToken = default);
        Task<SEO_Author?> UpdateWithFileAsync(SEO_AuthorUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class SEO_AuthorService : ISEO_AuthorService
    {
        private readonly IBaseRepository<SEO_Author> _baseRepository;
        private readonly IUploadService _uploadService;

        public SEO_AuthorService(
            IBaseRepository<SEO_Author> baseRepository,
            IUploadService uploadService)
        {
            _baseRepository = baseRepository;
            _uploadService = uploadService;
        }

        public async Task<SEO_Author> CreateWithFileAsync(SEO_AuthorCreateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            string? pathAvatar = null;
            if (request.avatarFile != null)
            {
                var uploadResult = await _uploadService.UploadSingleAsync(request.avatarFile, cancellationToken);
                if (uploadResult.Success && !string.IsNullOrWhiteSpace(uploadResult.Data?.ImageUrl))
                {
                    pathAvatar = uploadResult.Data.ImageUrl!.Trim();
                }
            }

            var entity = new SEO_Author
            {
                Name = request.Name,
                Url = request.Url,
                IsActive = request.IsActive,
                pathAvatar = pathAvatar
            };
            return await _baseRepository.CreateAsync(entity);
        }

        public async Task<SEO_Author?> UpdateWithFileAsync(SEO_AuthorUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _baseRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

            existing.Name = request.Name ?? existing.Name;
            existing.Url = request.Url ?? existing.Url;
            existing.IsActive = request.IsActive ?? existing.IsActive;

            if (request.newerAvatar != null)
            {
                var uploadResult = await _uploadService.UploadSingleAsync(request.newerAvatar, cancellationToken);
                if (uploadResult.Success && !string.IsNullOrWhiteSpace(uploadResult.Data?.ImageUrl))
                {
                    existing.pathAvatar = uploadResult.Data.ImageUrl!.Trim();
                }
            }

            return await _baseRepository.UpdateAsync(existing);
        }
    }
}

