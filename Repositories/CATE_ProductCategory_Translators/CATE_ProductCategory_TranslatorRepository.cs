using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CATE_ProductCategory_Translators
{
    public interface ICATE_ProductCategory_TranslatorRepository : IBaseRepository<CATE_ProductCategory_Translator>
    {
        Task<List<CATE_ProductCategory_Translator>> GetByProductCategoryIdAsync(int productCategoryId);
        Task<CATE_ProductCategory_Translator> CreateOrGetByProductCategoryIdAndLanguageAsync(int productCategoryId, int languageId);
    }

    public class CATE_ProductCategory_TranslatorRepository : BaseRepository<CATE_ProductCategory_Translator>, ICATE_ProductCategory_TranslatorRepository
    {
        public CATE_ProductCategory_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<CATE_ProductCategory_Translator>> GetByProductCategoryIdAsync(int productCategoryId)
        {
            return GetQueryable()
                .Where(x => x.ProductCategoryId == productCategoryId)
                .ToListAsync();
        }

        public async Task<CATE_ProductCategory_Translator> CreateOrGetByProductCategoryIdAndLanguageAsync(int productCategoryId, int languageId)
        {
            var existing = await GetQueryable()
                .FirstOrDefaultAsync(x => x.ProductCategoryId == productCategoryId && x.LanguageId == languageId);

            if (existing != null) return existing;

            var created = new CATE_ProductCategory_Translator
            {
                ProductCategoryId = productCategoryId,
                LanguageId = languageId
            };
            return await CreateAsync(created);
        }
    }
}
