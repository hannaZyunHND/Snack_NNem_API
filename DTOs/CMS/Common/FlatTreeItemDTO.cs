namespace Snack_NNem_BE.DTOs.CMS.Common
{
    public class FlatTreeItemDTO
    {
        public int Id { get; set; }
        public int? ParentId { get; set; }
        public string? Label { get; set; }
    }
}

