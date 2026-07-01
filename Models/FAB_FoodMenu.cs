using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("FAB_FoodMenu")]
    public class FAB_FoodMenu : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public bool? IsShowHomePage { get; set; }
        public string? cfFoodMenuGroup { get; set; }
        public string? cfFoodMenuPosition { get; set; }
        public string? cfFoodMenuGalleryPositionInMenuPage { get; set; }
        public string? pathGalleryArray { get; set; } // ["https://.../a.jpg","https://.../b.jpg"]
    }
}
