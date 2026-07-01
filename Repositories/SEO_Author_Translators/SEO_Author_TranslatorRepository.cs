using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.SEO_Author_Translators
{
    public interface ISEO_Author_TranslatorRepository : IBaseRepository<SEO_Author_Translator>
    {
        Task<List<SEO_Author_Translator>> GetByAuthorIdAsync(int authorId);
        Task<SEO_Author_Translator> CreateOrGetByAuthorIdAndLanguageAsync(int authorId, int languageId);
    }

    public class SEO_Author_TranslatorRepository : BaseRepository<SEO_Author_Translator>, ISEO_Author_TranslatorRepository
    {
        public SEO_Author_TranslatorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<SEO_Author_Translator>> GetByAuthorIdAsync(int authorId)
        {
            return GetQueryable()
                .Where(x => x.AuthorId == authorId)
                .ToListAsync();
        }

        public async Task<SEO_Author_Translator> CreateOrGetByAuthorIdAndLanguageAsync(int authorId, int languageId)
        {
            var existing = await GetQueryable()
                .FirstOrDefaultAsync(x => x.AuthorId == authorId && x.LanguageId == languageId);
            if (existing != null) return existing;

            var created = new SEO_Author_Translator
            {
                AuthorId = authorId,
                LanguageId = languageId
            };
            return await CreateAsync(created);
        }
    }
}
