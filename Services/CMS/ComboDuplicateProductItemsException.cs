namespace Snack_NNem_BE.Services.CMS
{
    /// <summary>
    /// Đã tồn tại combo khác (cùng sản phẩm cha) với cùng bộ ProductItemId trong chi tiết.
    /// </summary>
    public class ComboDuplicateProductItemsException : Exception
    {
        public ComboDuplicateProductItemsException()
            : base("Combo đã có trước đó")
        {
        }
    }
}
