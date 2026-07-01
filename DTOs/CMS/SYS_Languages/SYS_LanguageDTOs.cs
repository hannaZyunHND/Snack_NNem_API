using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.SYS_Languages
{
    public class SYS_LanguageCreateWithFileRequestDTO
    {
        public string? Name { get; set; }
        public string? FourDigitCode { get; set; }
        public string? TwoDigitCode { get; set; }
        public bool? IsMainLanguage { get; set; }

        // Ảnh cờ ban đầu
        public IFormFile? flagFile { get; set; }
    }

    public class SYS_LanguageUpdateWithFileRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? FourDigitCode { get; set; }
        public string? TwoDigitCode { get; set; }
        public bool? IsMainLanguage { get; set; }

        // Ảnh cờ mới khi update; null => giữ nguyên pathFlag hiện tại
        public IFormFile? newerFlag { get; set; }
    }

    public class SYS_LanguageCreateOrGetRequestDTO
    {
        public string? TwoDigitCode { get; set; }
        public string? FourDigitCode { get; set; }
        public string? Name { get; set; }
    }
}

