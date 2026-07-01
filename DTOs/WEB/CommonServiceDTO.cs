using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.DTOs.WEB
{
    public class RequestGetListWebsiteConfigByListConfigKey : RequestBaseDTO
    {
        public List<string> configKeys { get; set; }
    }

    public class ResponseGetListWebsiteConfigByListConfigKey : ResponseBaseDTO
    {
        public List<WebsiteConfigItemDTO> items { get; set; }
    }

    public class WebsiteConfigItemDTO : ResponseBaseDTO
    {
        public CONF_WebsiteConfig config { get; set; }
        public IEnumerable<CONF_WebsiteConfig_Translator> translators { get; set; }
    }

    public class RequestGetSystemWebsiteMenu : RequestBaseDTO
    {

    }

    public class ResponseGetSystemWebsiteMenu : ResponseBaseDTO
    {
        public List<HeaderMenuItem> items { get; set; }
    }

    public class HeaderMenuItem
    {
        public int? Id { get; set; }
        public string? TranslatedTitle { get; set; }
        public string? Url { get; set; }
        public int? ParentId { get; set; }
    }
}
