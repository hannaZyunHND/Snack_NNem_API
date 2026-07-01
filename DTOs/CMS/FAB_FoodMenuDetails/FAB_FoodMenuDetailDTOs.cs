namespace Snack_NNem_BE.DTOs.CMS.FAB_FoodMenuDetails
{
    /// <summary>
    /// Một dòng trong payload merge: có <see cref="Id"/> thì cập nhật bản ghi đó (thuộc đúng menu);
    /// không có <see cref="Id"/> (hoặc 0) thì tạo mới nếu có <see cref="ProductId"/>.
    /// </summary>
    public class FAB_FoodMenuDetailMergeItemDTO
    {
        public int? Id { get; set; }
        public int? ProductId { get; set; }
        public int? DisplayOrder { get; set; }
        public bool? IsActive { get; set; }
    }
}
