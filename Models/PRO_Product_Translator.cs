using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("PRO_Product_Translator")]
    public class PRO_Product_Translator : Base
    {
        public int? ProductId { get; set; }
        public int? LanguageId { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Unit { get; set; }
        public string? Description { get; set; }
        public string? ContentBody { get; set; }
        public string? TableOfContent { get; set; }
        public string? IngredientArray { get; set; } // [{ingredient: "", defaultChoosen: ""}]
        public string? DesignBlockArray { get; set; } //[{tit1le: "", description:"", galleryArray: "", group: ""}]
        public string? seoTitle { get; set; }
        public string? seoDescription { get; set; }
        public string? seoKeyword { get; set; }
        public int? seoAuthorId { get; set; }
        public string? seoSchema { get; set; }
    }
}
