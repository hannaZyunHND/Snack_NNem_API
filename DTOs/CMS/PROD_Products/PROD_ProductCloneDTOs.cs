using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.DTOs.CMS.PROD_Products
{
    public class PROD_ProductCloneResponseDTO
    {
        public PROD_Product? Product { get; set; }
        public List<PRO_Product_Translator> Translators { get; set; } = new();
    }
}

