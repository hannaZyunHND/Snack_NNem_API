using System.ComponentModel.DataAnnotations.Schema;

namespace Snack_NNem_BE.Models
{
    [Table("SYS_Language")]
    public class SYS_Language : Base
    {
        public string? Name { get; set; }
        public string? FourDigitCode { get; set; }
        public string? TwoDigitCode { get; set; }
        public bool? IsMainLanguage { get; set; }
        public string? pathFlag { get; set; }
    }
}
