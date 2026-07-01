using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.DTOs.WEB;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.FAB_FoodMenuDetails;
using Snack_NNem_BE.Repositories.FAB_FoodMenu_Translators;
using Snack_NNem_BE.Repositories.FAB_FoodMenus;
using Snack_NNem_BE.Repositories.PRO_Product_Translators;
using Snack_NNem_BE.Repositories.PROD_Products;
using Snack_NNem_BE.Repositories.SYS_Languages;

namespace Snack_NNem_BE.Services.WEB
{
    public interface IMenuService
    {
        Task<ResponseGetMenuInHomePage> GetMenuInHomePageAsync(RequestGetMenuInHomePage request);
        Task<ResponseGetMenuInMenuPage> GetMenuInMenuPageAsync(RequestGetMenuInMenuPage request);
    }

    public class MenuService : IMenuService
    {
        private readonly IFAB_FoodMenuRepository _foodMenuRepository;
        private readonly IFAB_FoodMenu_TranslatorRepository _foodMenuTranslatorRepository;
        private readonly IFAB_FoodMenuDetailRepository _foodMenuDetailRepository;
        private readonly IPROD_ProductRepository _productRepository;
        private readonly IPRO_Product_TranslatorRepository _productTranslatorRepository;
        private readonly ISYS_LanguageRepository _languageRepository;

        public MenuService(
            IFAB_FoodMenuRepository foodMenuRepository,
            IFAB_FoodMenu_TranslatorRepository foodMenuTranslatorRepository,
            IFAB_FoodMenuDetailRepository foodMenuDetailRepository,
            IPROD_ProductRepository productRepository,
            IPRO_Product_TranslatorRepository productTranslatorRepository,
            ISYS_LanguageRepository languageRepository)
        {
            _foodMenuRepository = foodMenuRepository;
            _foodMenuTranslatorRepository = foodMenuTranslatorRepository;
            _foodMenuDetailRepository = foodMenuDetailRepository;
            _productRepository = productRepository;
            _productTranslatorRepository = productTranslatorRepository;
            _languageRepository = languageRepository;
        }

        private async Task<SYS_Language> GetLanguageByPayloadPrefix(string twoLetterPrefix)
        {
            var query = await _languageRepository.GetQueryable()
                .FirstOrDefaultAsync(r => r.TwoDigitCode != null
                    && r.TwoDigitCode.ToLower() == twoLetterPrefix.ToLower());
            if (query == null) throw new Exception("LANGUAGE_NOT_ALLOW");
            return query;
        }

        public async Task<ResponseGetMenuInHomePage> GetMenuInHomePageAsync(RequestGetMenuInHomePage request)
        {
            if (request == null) throw new Exception("REQUEST_IS_NOT_NULL");

            var language = await GetLanguageByPayloadPrefix(request.languagePrefix ?? "fr");

            var menus = await _foodMenuRepository.GetQueryable()
                .Where(m => m.IsShowHomePage == true)
                .OrderBy(m => m.Id)
                .ToListAsync();

            if (menus.Count == 0)
            {
                return new ResponseGetMenuInHomePage
                {
                    menuItems = new List<MenuItem>(),
                    totalRecords = 0
                };
            }

            var menuIds = menus.Select(m => m.Id).ToList();

            var menuTranslators = await _foodMenuTranslatorRepository.GetQueryable()
                .Where(t => t.FoodMenuId != null && menuIds.Contains(t.FoodMenuId.Value) && t.LanguageId == language.Id)
                .ToListAsync();

            var translatorByMenuId = menuTranslators
                .GroupBy(t => t.FoodMenuId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var details = await _foodMenuDetailRepository.GetQueryable()
                .Where(d => d.FoodMenuId != null && menuIds.Contains(d.FoodMenuId.Value) && d.IsActive != false)
                .OrderBy(d => d.DisplayOrder ?? int.MaxValue)
                .ThenBy(d => d.Id)
                .ToListAsync();

            var productIds = details
                .Where(d => d.ProductId != null)
                .Select(d => d.ProductId!.Value)
                .Distinct()
                .ToList();

            var products = await _productRepository.GetQueryable()
                .Where(p => productIds.Contains(p.Id) && p.IsActive != false)
                .ToListAsync();
            var productById = products.ToDictionary(p => p.Id);

            var productTranslators = await _productTranslatorRepository.GetQueryable()
                .Where(t => t.ProductId != null && productIds.Contains(t.ProductId.Value) && t.LanguageId == language.Id)
                .ToListAsync();

            var translatorByProductId = productTranslators
                .GroupBy(t => t.ProductId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var detailsByMenuId = details.GroupBy(d => d.FoodMenuId!.Value).ToDictionary(g => g.Key, g => g.ToList());

            var menuItems = new List<MenuItem>();
            foreach (var menu in menus)
            {
                translatorByMenuId.TryGetValue(menu.Id, out var menuTranslator);

                var rowProducts = new List<ProductInMenuItem>();
                if (detailsByMenuId.TryGetValue(menu.Id, out var menuDetails))
                {
                    foreach (var d in menuDetails)
                    {
                        if (d.ProductId == null) continue;
                        if (!productById.TryGetValue(d.ProductId.Value, out var prod)) continue;
                        translatorByProductId.TryGetValue(d.ProductId.Value, out var pTrans);

                        rowProducts.Add(new ProductInMenuItem
                        {
                            Id = prod.Id,
                            Url = prod.Url,
                            HeadingTitle = pTrans?.HeadingTitle,
                            Description = pTrans?.Description,
                            Price = prod.DiscountPrice ?? prod.DefaultPrice,
                            Unit = pTrans?.Unit ?? prod.Unit,
                            DisplayOrder = d.DisplayOrder
                        });
                    }
                }

                menuItems.Add(new MenuItem
                {
                    menu = menu,
                    translator = menuTranslator,
                    products = rowProducts
                });
            }

            return new ResponseGetMenuInHomePage
            {
                menuItems = menuItems,
                totalRecords = menuItems.Count
            };
        }

        public async Task<ResponseGetMenuInMenuPage> GetMenuInMenuPageAsync(RequestGetMenuInMenuPage request)
        {
            if (request == null) throw new Exception("REQUEST_IS_NOT_NULL");

            var language = await GetLanguageByPayloadPrefix(request.languagePrefix ?? "fr");

            var menus = await _foodMenuRepository.GetQueryable()
                .OrderBy(m => m.Id)
                .ToListAsync();

            if (menus.Count == 0)
            {
                return new ResponseGetMenuInMenuPage
                {
                    menuItems = new List<PageMenu__MenuItem>(),
                    totalRecords = 0
                };
            }

            var menuIds = menus.Select(m => m.Id).ToList();

            var menuTranslators = await _foodMenuTranslatorRepository.GetQueryable()
                .Where(t => t.FoodMenuId != null && menuIds.Contains(t.FoodMenuId.Value) && t.LanguageId == language.Id)
                .ToListAsync();
            var translatorByMenuId = menuTranslators
                .GroupBy(t => t.FoodMenuId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var details = await _foodMenuDetailRepository.GetQueryable()
                .Where(d => d.FoodMenuId != null && menuIds.Contains(d.FoodMenuId.Value) && d.IsActive != false)
                .OrderBy(d => d.DisplayOrder ?? int.MaxValue)
                .ThenBy(d => d.Id)
                .ToListAsync();

            var detailsByMenuId = details
                .GroupBy(d => d.FoodMenuId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            var productIds = details
                .Where(d => d.ProductId != null)
                .Select(d => d.ProductId!.Value)
                .Distinct()
                .ToList();

            var products = await _productRepository.GetQueryable()
                .Where(p => productIds.Contains(p.Id) && p.IsActive != false)
                .ToListAsync();
            var productById = products.ToDictionary(p => p.Id);

            // Dùng DisplayOrder của FAB_FoodMenuDetail để sắp xếp product (parent) trong menu.
            var detailByProductId = details
                .Where(d => d.ProductId != null)
                .GroupBy(d => d.ProductId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var allRootParentIds = new HashSet<int>();
            foreach (var menu in menus)
            {
                if (!detailsByMenuId.TryGetValue(menu.Id, out var md)) continue;
                foreach (var p in GetRootProductsForMenuDetails(md, productById))
                    allRootParentIds.Add(p.Id);
            }

            var allChildren = allRootParentIds.Count == 0
                ? new List<PROD_Product>()
                : await _productRepository.GetQueryable()
                    .Where(p => p.ParentId != null && allRootParentIds.Contains(p.ParentId.Value) && p.IsActive != false)
                    .OrderBy(p => p.Id)
                    .ToListAsync();

            var childrenByParentId = allChildren
                .GroupBy(p => p.ParentId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            var translatorProductIds = productIds
                .Concat(allChildren.Select(c => c.Id))
                .Distinct()
                .ToList();

            var productTranslators = await _productTranslatorRepository.GetQueryable()
                .Where(t => t.ProductId != null && translatorProductIds.Contains(t.ProductId.Value) && t.LanguageId == language.Id)
                .ToListAsync();
            var translatorByProductId = productTranslators
                .GroupBy(t => t.ProductId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            var result = new List<PageMenu__MenuItem>();
            foreach (var menu in menus)
            {
                translatorByMenuId.TryGetValue(menu.Id, out var menuTranslator);

                var productsInMenu = new List<PageMenu__ProductInMenuItem>();
                if (detailsByMenuId.TryGetValue(menu.Id, out var menuDetails))
                {
                    var parents = GetRootProductsForMenuDetails(menuDetails, productById);

                    foreach (var parent in parents)
                    {
                        translatorByProductId.TryGetValue(parent.Id, out var parentTr);
                        detailByProductId.TryGetValue(parent.Id, out var parentDetail);

                        var childs = new List<PageMenu__ProductChildInMenuItem>();
                        if (childrenByParentId.TryGetValue(parent.Id, out var childProds))
                        {
                            foreach (var child in childProds.OrderBy(c => c.Id))
                            {
                                translatorByProductId.TryGetValue(child.Id, out var childTr);

                                childs.Add(new PageMenu__ProductChildInMenuItem
                                {
                                    Id = child.Id,
                                    Url = child.Url,
                                    Avatar = child.pathAvatar,
                                    HeadingTitle = childTr?.HeadingTitle,
                                    Description = childTr?.Description,
                                    Price = child.DiscountPrice ?? child.DefaultPrice,
                                    Unit = childTr?.Unit ?? child.Unit,
                                    DisplayOrder = null
                                });
                            }
                        }

                        productsInMenu.Add(new PageMenu__ProductInMenuItem
                        {
                            Id = parent.Id,
                            Url = parent.Url,
                            Avatar = parent.pathAvatar,
                            HeadingTitle = parentTr?.HeadingTitle,
                            Description = parentTr?.Description,
                            Price = parent.DiscountPrice ?? parent.DefaultPrice,
                            Unit = parentTr?.Unit ?? parent.Unit,
                            DisplayOrder = parentDetail?.DisplayOrder,
                            Childs = childs
                        });
                    }

                    productsInMenu = productsInMenu
                        .OrderBy(p => p.DisplayOrder ?? int.MaxValue)
                        .ThenBy(p => p.Id)
                        .ToList();
                }

                result.Add(new PageMenu__MenuItem
                {
                    menu = menu,
                    translator = menuTranslator,
                    products = productsInMenu
                });
            }

            return new ResponseGetMenuInMenuPage
            {
                menuItems = result,
                totalRecords = result.Count
            };
        }

        /// <summary>
        /// Sản phẩm "root" trong một menu: không có ParentId hoặc parent không nằm trong tập sản phẩm xuất hiện ở menu đó.
        /// </summary>
        private static List<PROD_Product> GetRootProductsForMenuDetails(
            List<FAB_FoodMenuDetail> menuDetails,
            Dictionary<int, PROD_Product> productById)
        {
            var idsInMenu = menuDetails
                .Where(d => d.ProductId != null)
                .Select(d => d.ProductId!.Value)
                .Distinct()
                .ToList();

            var prodsInThisMenu = idsInMenu
                .Where(productById.ContainsKey)
                .Select(id => productById[id])
                .ToList();

            var prodByIdInMenu = prodsInThisMenu.ToDictionary(p => p.Id);
            return prodsInThisMenu
                .Where(p => p.ParentId == null || !prodByIdInMenu.ContainsKey(p.ParentId.Value))
                .ToList();
        }
    }
}
