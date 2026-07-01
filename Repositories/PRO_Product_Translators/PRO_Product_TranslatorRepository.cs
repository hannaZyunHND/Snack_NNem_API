using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PRO_Product_Translators
{
    public interface IPRO_Product_TranslatorRepository : IBaseRepository<PRO_Product_Translator>
    {
        Task<List<PRO_Product_Translator>> GetByProductIdAsync(int productId);
        Task<PRO_Product_Translator?> GetByProductIdAndLanguageIdAsync(int productId, int languageId);
        Task<PRO_Product_Translator> CreateOrGetByProductIdAndLanguageAsync(int productId, int languageId);
    }

    public class PRO_Product_TranslatorRepository : BaseRepository<PRO_Product_Translator>, IPRO_Product_TranslatorRepository
    {
        public PRO_Product_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<PRO_Product_Translator>> GetByProductIdAsync(int productId)
        {
            return GetQueryable()
                .Where(x => x.ProductId == productId)
                .ToListAsync();
        }

        public Task<PRO_Product_Translator?> GetByProductIdAndLanguageIdAsync(int productId, int languageId)
        {
            return GetQueryable()
                .FirstOrDefaultAsync(x => x.ProductId == productId && x.LanguageId == languageId);
        }

        public async Task<PRO_Product_Translator> CreateOrGetByProductIdAndLanguageAsync(int productId, int languageId)
        {
            var existing = await GetQueryable()
                .FirstOrDefaultAsync(x => x.ProductId == productId && x.LanguageId == languageId);

            if (existing != null) return existing;

            var created = new PRO_Product_Translator
            {
                ProductId = productId,
                LanguageId = languageId
            };
            return await CreateAsync(created);
        }
    }
}
