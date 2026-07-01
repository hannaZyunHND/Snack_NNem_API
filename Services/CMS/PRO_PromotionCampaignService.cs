using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.PRO_PromotionCampaigns;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.PRO_PromotionCampaigns;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IPRO_PromotionCampaignService
    {
        Task<PRO_PromotionCampaign> CreateWithFileAsync(PRO_PromotionCampaignCreateWithFileRequestDTO request, CancellationToken cancellationToken = default);
        Task<PRO_PromotionCampaign?> UpdateWithFileAsync(PRO_PromotionCampaignUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class PRO_PromotionCampaignService : IPRO_PromotionCampaignService
    {
        private readonly IPRO_PromotionCampaignRepository _campaignRepository;
        private readonly IUploadService _uploadService;

        public PRO_PromotionCampaignService(
            IPRO_PromotionCampaignRepository campaignRepository,
            IUploadService uploadService)
        {
            _campaignRepository = campaignRepository;
            _uploadService = uploadService;
        }

        public async Task<PRO_PromotionCampaign> CreateWithFileAsync(PRO_PromotionCampaignCreateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var bannerPath = await UploadSinglePathAsync(request.bannerFile, cancellationToken);
            var gallery = await UploadMultiplePathsAsync(request.galleryFiles, cancellationToken);

            var entity = new PRO_PromotionCampaign
            {
                Name = request.Name,
                Url = request.Url,
                UrlLandingPage = request.UrlLandingPage,
                TotalPush = request.TotalPush,
                TotalSeen = request.TotalSeen,
                pathBanner = bannerPath,
                pathGalleryArray = gallery.Count > 0 ? JsonConvert.SerializeObject(gallery) : null,
                DisplayPosition = request.DisplayPosition,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                IsActive = request.IsActive
            };

            return await _campaignRepository.CreateAsync(entity);
        }

        public async Task<PRO_PromotionCampaign?> UpdateWithFileAsync(PRO_PromotionCampaignUpdateWithFileRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _campaignRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

            existing.Name = request.Name ?? existing.Name;
            existing.Url = request.Url ?? existing.Url;
            existing.UrlLandingPage = request.UrlLandingPage ?? existing.UrlLandingPage;
            existing.TotalPush = request.TotalPush ?? existing.TotalPush;
            existing.TotalSeen = request.TotalSeen ?? existing.TotalSeen;
            existing.DisplayPosition = request.DisplayPosition ?? existing.DisplayPosition;
            existing.StartDate = request.StartDate ?? existing.StartDate;
            existing.EndDate = request.EndDate ?? existing.EndDate;
            existing.IsActive = request.IsActive ?? existing.IsActive;

            var nextBanner = request.currentBannerPath ?? existing.pathBanner;
            var uploadedBanner = await UploadSinglePathAsync(request.newerBanner, cancellationToken);
            if (!string.IsNullOrWhiteSpace(uploadedBanner))
            {
                nextBanner = uploadedBanner;
            }
            existing.pathBanner = nextBanner;

            List<string> currentGallery;
            if (request.currentGalleryArray != null)
            {
                currentGallery = request.currentGalleryArray
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(x => x.Trim())
                    .ToList();
            }
            else
            {
                currentGallery = JsonConvert.DeserializeObject<List<string>>(existing.pathGalleryArray ?? "[]") ?? new List<string>();
            }

            var newerPaths = await UploadMultiplePathsAsync(request.newerGallery, cancellationToken);
            currentGallery.AddRange(newerPaths);
            existing.pathGalleryArray = currentGallery.Count > 0 ? JsonConvert.SerializeObject(currentGallery) : null;

            return await _campaignRepository.UpdateAsync(existing);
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
