using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.POST_Post_Translators
{
    public interface IPOST_Post_TranslatorRepository : IBaseRepository<POST_Post_Translator>
    {
        Task<List<POST_Post_Translator>> GetByPostIdAsync(int postId);
        Task<POST_Post_Translator?> GetByPostIdAndLanguageIdAsync(int postId, int languageId);
        Task<POST_Post_Translator> CreateOrGetByPostIdAndLanguageAsync(int postId, int languageId);
    }

    public class POST_Post_TranslatorRepository : BaseRepository<POST_Post_Translator>, IPOST_Post_TranslatorRepository
    {
        public POST_Post_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<POST_Post_Translator>> GetByPostIdAsync(int postId)
        {
            return GetQueryable()
                .Where(x => x.ProductId == postId)
                .ToListAsync();
        }

        public Task<POST_Post_Translator?> GetByPostIdAndLanguageIdAsync(int postId, int languageId)
        {
            return GetQueryable()
                .FirstOrDefaultAsync(x => x.ProductId == postId && x.LanguageId == languageId);
        }

        public async Task<POST_Post_Translator> CreateOrGetByPostIdAndLanguageAsync(int postId, int languageId)
        {
            var existing = await GetByPostIdAndLanguageIdAsync(postId, languageId);
            if (existing != null) return existing;

            var created = new POST_Post_Translator
            {
                ProductId = postId,
                LanguageId = languageId
            };
            return await CreateAsync(created);
        }
    }
}
