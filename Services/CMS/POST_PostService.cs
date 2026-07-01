using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.DTOs.CMS.POST_Posts;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IPOST_PostService
    {
        Task<POST_PostWithCategoryIdsResponseDTO> CreateWithFileAndListCategoryAsync(POST_PostCreateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default);
        Task<POST_PostWithCategoryIdsResponseDTO?> UpdateWithFileAndListCategoryAsync(POST_PostUpdateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default);
        Task<POST_PostWithCategoryIdsResponseDTO?> GetByIdWithListCategoryAsync(int id);
    }

    public class POST_PostService : IPOST_PostService
    {
        private readonly IBaseRepository<POST_Post> _postRepository;
        private readonly IBaseRepository<POST_PostInCategory> _postInCategoryRepository;
        private readonly IUploadService _uploadService;

        public POST_PostService(
            IBaseRepository<POST_Post> postRepository,
            IBaseRepository<POST_PostInCategory> postInCategoryRepository,
            IUploadService uploadService)
        {
            _postRepository = postRepository;
            _postInCategoryRepository = postInCategoryRepository;
            _uploadService = uploadService;
        }

        public async Task<POST_PostWithCategoryIdsResponseDTO> CreateWithFileAndListCategoryAsync(POST_PostCreateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default)
        {
            var avatar = await UploadSinglePathAsync(request.avatarFile, cancellationToken);

            var entity = new POST_Post
            {
                Name = request.Name,
                Url = request.Url,
                cfPostType = request.cfPostType,
                IsActive = request.IsActive,
                pathAvatar = avatar
            };

            var created = await _postRepository.CreateAsync(entity);
            var postCategoryIds = request.PostCategoryIds?.Distinct().ToList() ?? new List<int>();
            await ReplacePostCategoriesAsync(created.Id, postCategoryIds);

            return new POST_PostWithCategoryIdsResponseDTO
            {
                Post = created,
                PostCategoryIds = postCategoryIds
            };
        }

        public async Task<POST_PostWithCategoryIdsResponseDTO?> UpdateWithFileAndListCategoryAsync(POST_PostUpdateWithFileAndListCategoryRequestDTO request, CancellationToken cancellationToken = default)
        {
            var existing = await _postRepository.GetByIdAsync(request.Id);
            if (existing == null) return null;

            existing.Name = request.Name ?? existing.Name;
            existing.Url = request.Url ?? existing.Url;
            existing.cfPostType = request.cfPostType ?? existing.cfPostType;
            existing.IsActive = request.IsActive ?? existing.IsActive;

            var newerAvatar = await UploadSinglePathAsync(request.newerAvatar, cancellationToken);
            if (!string.IsNullOrWhiteSpace(newerAvatar))
            {
                existing.pathAvatar = newerAvatar;
            }

            var updated = await _postRepository.UpdateAsync(existing);
            var postCategoryIds = request.PostCategoryIds?.Distinct().ToList() ?? new List<int>();
            await ReplacePostCategoriesAsync(updated.Id, postCategoryIds);

            return new POST_PostWithCategoryIdsResponseDTO
            {
                Post = updated,
                PostCategoryIds = postCategoryIds
            };
        }

        public async Task<POST_PostWithCategoryIdsResponseDTO?> GetByIdWithListCategoryAsync(int id)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null) return null;

            var postCategoryIds = await _postInCategoryRepository.GetQueryable()
                .Where(x => x.PostId == id)
                .Select(x => x.PostCategoryId)
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .Distinct()
                .ToListAsync();

            return new POST_PostWithCategoryIdsResponseDTO
            {
                Post = post,
                PostCategoryIds = postCategoryIds
            };
        }

        private async Task ReplacePostCategoriesAsync(int postId, List<int> postCategoryIds)
        {
            var oldRows = await _postInCategoryRepository.GetQueryable()
                .Where(x => x.PostId == postId)
                .ToListAsync();

            if (oldRows.Count > 0)
            {
                await _postInCategoryRepository.HardDeleteMultipleAsync(oldRows);
            }

            if (postCategoryIds.Count == 0) return;

            var newRows = postCategoryIds.Select((postCategoryId, index) => new POST_PostInCategory
            {
                PostId = postId,
                PostCategoryId = postCategoryId,
                IsMainCategory = index == 0
            }).ToList();

            await _postInCategoryRepository.CreateMultipleAsync(newRows);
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
    }
}

