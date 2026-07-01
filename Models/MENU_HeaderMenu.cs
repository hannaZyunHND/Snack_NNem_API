using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("MENU_HeaderMenu")]
    public class MENU_HeaderMenu : Base
    {
        public string? Name { get; set; }
        public string? Url { get; set; }
        public string? pathIcon { get; set; }
        public int? ParentId { get; set; }
    }
}
