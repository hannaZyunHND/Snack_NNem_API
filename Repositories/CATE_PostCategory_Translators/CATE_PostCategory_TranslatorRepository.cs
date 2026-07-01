using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CATE_PostCategory_Translators
{
    public interface ICATE_PostCategory_TranslatorRepository : IBaseRepository<CATE_PostCategory_Translator>
    {
        Task<List<CATE_PostCategory_Translator>> GetByPostCategoryIdAsync(int postCategoryId);
        Task<CATE_PostCategory_Translator> CreateOrGetByPostCategoryIdAndLanguageAsync(int postCategoryId, int languageId);
    }

    public class CATE_PostCategory_TranslatorRepository : BaseRepository<CATE_PostCategory_Translator>, ICATE_PostCategory_TranslatorRepository
    {
        public CATE_PostCategory_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<CATE_PostCategory_Translator>> GetByPostCategoryIdAsync(int postCategoryId)
        {
            return GetQueryable()
                .Where(x => x.PostCategoryId == postCategoryId)
                .ToListAsync();
        }

        public async Task<CATE_PostCategory_Translator> CreateOrGetByPostCategoryIdAndLanguageAsync(int postCategoryId, int languageId)
        {
            var existing = await GetQueryable()
                .FirstOrDefaultAsync(x => x.PostCategoryId == postCategoryId && x.LanguageId == languageId);

            if (existing != null) return existing;

            var created = new CATE_PostCategory_Translator
            {
                PostCategoryId = postCategoryId,
                LanguageId = languageId
            };
            return await CreateAsync(created);
        }
    }
}
