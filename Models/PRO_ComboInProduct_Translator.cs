using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("PRO_ComboInProduct_Translator")]
    public class PRO_ComboInProduct_Translator : Base
    {
        public int? ComboId { get; set; }
        public int? LanguageId { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Unit { get; set; }
        public string? Description { get; set; }
    }
}

