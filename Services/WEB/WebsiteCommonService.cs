using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.DTOs.WEB;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.CONF_WebsiteConfig_Translators;
using Snack_NNem_BE.Repositories.CONF_WebsiteConfigs;
using Snack_NNem_BE.Repositories.MENU_HeaderMenu_Translators;
using Snack_NNem_BE.Repositories.MENU_HeaderMenus;
using Snack_NNem_BE.Repositories.SYS_Languages;

namespace Snack_NNem_BE.Services.WEB
{
    public interface IWebsiteCommonService
    {
        Task<ResponseGetListWebsiteConfigByListConfigKey> GetListWebsiteConfigByListConfigKeyAsync(RequestGetListWebsiteConfigByListConfigKey request);
        Task<ResponseGetSystemWebsiteMenu> GetSystemWebsiteMenu(RequestGetSystemWebsiteMenu request);
    }

    public class WebsiteCommonService : IWebsiteCommonService
    {
        private readonly ICONF_WebsiteConfigRepository _websiteConfigRepository;
        private readonly ICONF_WebsiteConfig_TranslatorRepository _websiteConfigTranslatorRepository;
        private readonly ISYS_LanguageRepository _languageRepository;
        private readonly IMENU_HeaderMenuRepository _headerMenuRepository;
        private readonly IMENU_HeaderMenu_TranslatorRepository _headerMenuTranslatorRepository;
        public WebsiteCommonService(
            ICONF_WebsiteConfigRepository websiteConfigRepository,
            ICONF_WebsiteConfig_TranslatorRepository websiteConfigTranslatorRepository,
            ISYS_LanguageRepository languageRepository,
            IMENU_HeaderMenuRepository headerMenuRepository,
            IMENU_HeaderMenu_TranslatorRepository headerMenuTranslatorRepository)
        {
            _websiteConfigRepository = websiteConfigRepository;
            _websiteConfigTranslatorRepository = websiteConfigTranslatorRepository;
            _languageRepository = languageRepository;
            _headerMenuRepository = headerMenuRepository;
            _headerMenuTranslatorRepository = headerMenuTranslatorRepository;
        }

        private async Task<SYS_Language> GetLanguageByPayloadPrefix(string twoLetterPrefix)
        {
            var query = await _languageRepository.GetQueryable()
                .FirstOrDefaultAsync(r => r.TwoDigitCode != null
                    && r.TwoDigitCode.ToLower() == twoLetterPrefix.ToLower());
            if (query == null) throw new Exception("LANGUAGE_NOT_ALLOW");
            return query;
        }
        public async Task<ResponseGetListWebsiteConfigByListConfigKey> GetListWebsiteConfigByListConfigKeyAsync(RequestGetListWebsiteConfigByListConfigKey request)
        {
            if (request == null) throw new Exception("REQUEST_IS_NOT_NULL");
            if (request.configKeys == null || request.configKeys.Count == 0) throw new Exception("CONFIG_KEYS_REQUIRED");

            var language = await GetLanguageByPayloadPrefix(request.languagePrefix ?? "fr");

            var websiteConfigQueryable = _websiteConfigRepository.GetQueryable()
                .Where(r => request.configKeys.Contains(r.ConfigKey));
            var translatorByLang = _websiteConfigTranslatorRepository.GetQueryable()
                .Where(ct => ct.LanguageId == language.Id);

            var pairs = await (
                from c in websiteConfigQueryable
                join ct in translatorByLang on c.Id equals ct.WebsiteConfigId
                select new { c, ct }
            ).ToListAsync();

            var items = pairs
                .GroupBy(x => x.c.Id)
                .Select(g => new WebsiteConfigItemDTO
                {
                    config = g.First().c,
                    translators = g.Select(x => x.ct).ToList()
                })
                .ToList();

            var order = request.configKeys
                .Select((key, index) => (key, index))
                .ToDictionary(t => t.key, t => t.index);
            items = items
                .OrderBy(i => order.GetValueOrDefault(i.config.ConfigKey, int.MaxValue))
                .ToList();

            var response = new ResponseGetListWebsiteConfigByListConfigKey();
            response.items = items;
            return response;
        }

        public async Task<ResponseGetSystemWebsiteMenu> GetSystemWebsiteMenu(RequestGetSystemWebsiteMenu request)
        {
            if (request == null) throw new Exception("REQUEST_IS_NOT_NULL");

            var language = await GetLanguageByPayloadPrefix(request.languagePrefix ?? "fr");

            var menus = await _headerMenuRepository.GetQueryable()
                .OrderBy(m => m.Id)
                .ToListAsync();

            if (menus.Count == 0)
            {
                return new ResponseGetSystemWebsiteMenu
                {
                    items = new List<HeaderMenuItem>(),
                    totalRecords = 0
                };
            }

            var menuIds = menus.Select(m => m.Id).ToList();
            var translators = await _headerMenuTranslatorRepository.GetQueryable()
                .Where(t => t.MenuId != null && menuIds.Contains(t.MenuId.Value) && t.LanguageId == language.Id)
                .ToListAsync();

            var translatorByMenuId = translators
                .GroupBy(t => t.MenuId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var items = menus.Select(m =>
            {
                translatorByMenuId.TryGetValue(m.Id, out var tr);
                return new HeaderMenuItem
                {
                    Id = m.Id,
                    ParentId = m.ParentId,
                    Url = m.Url,
                    TranslatedTitle = tr?.Title ?? m.Name
                };
            }).ToList();

            return new ResponseGetSystemWebsiteMenu
            {
                items = items,
                totalRecords = items.Count
            };
        }
    }
}
