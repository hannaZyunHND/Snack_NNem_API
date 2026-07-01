    using Microsoft.AspNetCore.Http;

    namespace Snack_NNem_BE.DTOs.CMS.MENU_HeaderMenus
    {
        public class MENU_HeaderMenuCreateWithFileRequestDTO
        {
            public string? Name { get; set; }
            public string? Url { get; set; }
            public int? ParentId { get; set; }

            public IFormFile? iconFile { get; set; }
        }

        public class MENU_HeaderMenuUpdateWithFileRequestDTO
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public string? Url { get; set; }
            public int? ParentId { get; set; }

            public string? currentIconPath { get; set; }
            public IFormFile? newerIconFile { get; set; }
        }
    }

