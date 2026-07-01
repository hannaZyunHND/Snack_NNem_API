using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("MENU_HeaderMenu_Translator")]
    public class MENU_HeaderMenu_Translator : Base
    {
        public string? Title { get; set; }
        public int? LanguageId { get; set; }
        public int? MenuId { get; set; }
    }
}

