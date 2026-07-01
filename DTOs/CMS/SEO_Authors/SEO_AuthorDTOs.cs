using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.SEO_Authors
{
    public class SEO_AuthorCreateWithFileRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public bool? IsActive { get; set; }
        public IFormFile? avatarFile { get; set; }
    }

    public class SEO_AuthorUpdateWithFileRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public bool? IsActive { get; set; }
        public IFormFile? newerAvatar { get; set; }
    }
}

