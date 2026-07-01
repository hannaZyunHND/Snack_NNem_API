using Microsoft.AspNetCore.Http;

namespace Snack_NNem_BE.DTOs.CMS.FAB_FoodMenus
{
    public class FAB_FoodMenuCreateWithFileRequestDTO
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public bool? IsShowHomePage { get; set; }
        public string? cfFoodMenuGroup { get; set; }
        public string? cfFoodMenuPosition { get; set; }
        public string? cfFoodMenuGalleryPositionInMenuPage { get; set; }
        public List<IFormFile>? galleryFiles { get; set; }
    }

    public class FAB_FoodMenuUpdateWithFileRequestDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Url { get; set; }
        public bool? IsShowHomePage { get; set; }
        public string? cfFoodMenuGroup { get; set; }
        public string? cfFoodMenuPosition { get; set; }
        public string? cfFoodMenuGalleryPositionInMenuPage { get; set; }
        public List<string>? currentGalleryArray { get; set; }
        public List<IFormFile>? newerGallery { get; set; }
    }
}
