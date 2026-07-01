using Snack_NNem_BE.DTOs.CMS.SYS_Languages;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Services.CMS
{
    public interface ISYS_LanguageService
    {
        Task<SYS_Language> CreateWithFileAsync(SYS_LanguageCreateWithFileRequestDTO request, CancellationToken cancellationToken = default);
        Task<SYS_Language?> UpdateWithFileAsync(SYS_LanguageUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class SYS_LanguageService : ISYS_LanguageService
    {
        private readonly IBaseRepository<SYS_Language> _baseRepository;
        private readonly IUploadService _uploadService;

        public SYS_LanguageService(
            IBaseRepository<SYS_Language> baseRepository,
            IUploadService uploadService)
        {
            _baseRepository = baseRepository;
            _uploadService = uploadService;
        }

        public async Task<SYS_Language> CreateWithFileAsync(SYS_LanguageCreateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            string? pathFlag = null;
            if (request.flagFile != null)
            {
                var uploadResult = await _uploadService.UploadSingleAsync(request.flagFile, cancellationToken);
                if (uploadResult.Success && !string.IsNullOrWhiteSpace(uploadResult.Data?.ImageUrl))
                {
                    pathFlag = uploadResult.Data.ImageUrl!.Trim();
                }
            }

            var entity = new SYS_Language
            {
                Name = request.Name,
                FourDigitCode = request.FourDigitCode,
                TwoDigitCode = request.TwoDigitCode,
                IsMainLanguage = request.IsMainLanguage,
                pathFlag = pathFlag
            };

            return await _baseRepository.CreateAsync(entity);
        }

        public async Task<SYS_Language?> UpdateWithFileAsync(SYS_LanguageUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _baseRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

            existing.Name = request.Name ?? existing.Name;
            existing.FourDigitCode = request.FourDigitCode ?? existing.FourDigitCode;
            existing.TwoDigitCode = request.TwoDigitCode ?? existing.TwoDigitCode;
            existing.IsMainLanguage = request.IsMainLanguage ?? existing.IsMainLanguage;

            // path đơn: nếu không có file mới thì giữ nguyên, có thì thay thế
            if (request.newerFlag != null)
            {
                var uploadResult = await _uploadService.UploadSingleAsync(request.newerFlag, cancellationToken);
                if (uploadResult.Success && !string.IsNullOrWhiteSpace(uploadResult.Data?.ImageUrl))
                {
                    existing.pathFlag = uploadResult.Data.ImageUrl!.Trim();
                }
            }

            return await _baseRepository.UpdateAsync(existing);
        }
    }
}

