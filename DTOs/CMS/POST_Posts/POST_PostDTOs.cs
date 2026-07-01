using Microsoft.AspNetCore.Http;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.DTOs.CMS.POST_Posts
{
    public class POST_PostCreateWithFileAndListCategoryRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfPostType { get; set; }
        public bool? IsActive { get; set; }

        public IFormFile? avatarFile { get; set; }
        public List<int>? PostCategoryIds { get; set; }
    }

    public class POST_PostUpdateWithFileAndListCategoryRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? cfPostType { get; set; }
        public bool? IsActive { get; set; }

        public IFormFile? newerAvatar { get; set; }
        public List<int>? PostCategoryIds { get; set; }
    }

    public class POST_PostWithCategoryIdsResponseDTO
    {
        public POST_Post? Post { get; set; }
        public List<int> PostCategoryIds { get; set; } = new();
    }
}

