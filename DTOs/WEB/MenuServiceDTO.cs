using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.DTOs.WEB
{
    public class MenuServiceDTO
    {
    }


    public class RequestGetMenuInHomePage : RequestBaseDTO
    {

    }

    public class ResponseGetMenuInHomePage : ResponseBaseDTO
    {
        public List<MenuItem> menuItems { get; set; }
    }

    public class MenuItem
    {
        public FAB_FoodMenu menu { get; set; }
        public FAB_FoodMenu_Translator? translator { get; set; }
        public List<ProductInMenuItem> products { get; set; }
    }

    public class ProductInMenuItem
    {
        public int? Id { get; set; }
        public string? Url { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? Unit { get; set; }
        public int? DisplayOrder { get; set; }

    }

    public class RequestGetMenuInMenuPage : RequestBaseDTO
    {

    }

    public class ResponseGetMenuInMenuPage : ResponseBaseDTO
    {
        public List<PageMenu__MenuItem> menuItems { get; set; }
    }

    public class PageMenu__ProductInMenuItem
    {
        public int? Id { get; set; }
        public string? Url { get; set; }
        public string? Avatar { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? Unit { get; set; }
        public int? DisplayOrder { get; set; }
        public List<PageMenu__ProductChildInMenuItem> Childs { get; set; } = new();
    }

    public class PageMenu__ProductChildInMenuItem
    {
        public int? Id { get; set; }
        public string? Url { get; set; }
        public string? Avatar { get; set; }
        public string? HeadingTitle { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public string? Unit { get; set; }
        public int? DisplayOrder { get; set; }
    }



    public class PageMenu__MenuItem
    {
        public FAB_FoodMenu menu { get; set; }
        public FAB_FoodMenu_Translator? translator { get; set; }
        public List<PageMenu__ProductInMenuItem> products { get; set; }
    }
}
