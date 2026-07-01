using System.ComponentModel.DataAnnotations;

namespace Snack_NNem_BE.Models
{
    public class Base
    {
        [Key]
        public int Id { get; set; }
        public string? ISO_Code { get; set; }
        public string? ExtraPropertyJson { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.UtcNow;
        public string? CreatedById { get; set; }
        public string? CreatedByUsername { get; set; }
        public DateTime? LastUpdatedDate { get; set; }
        public string? LastUpdatedById { get; set; }
        public string? LastUpdatedByUsername { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? DeletedDate { get; set; }
        public string? DeletedById { get; set; }
        public string? DeletedByUsername { get; set; }
    }
}
