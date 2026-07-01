using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.SYS_Languages
{
    public interface ISYS_LanguageRepository : IBaseRepository<SYS_Language>
    {
        Task<SYS_Language?> GetMainLanguageAsync();
        Task<SYS_Language?> SetMainLanguageAsync(int languageId);
        Task<SYS_Language> CreateOrGetLanguageAsync(string twoDigitCode, string? fourDigitCode = null, string? name = null);
    }

    public class SYS_LanguageRepository : BaseRepository<SYS_Language>, ISYS_LanguageRepository
    {
        public SYS_LanguageRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<SYS_Language?> GetMainLanguageAsync()
        {
            return GetQueryable()
                .Where(x => x.IsMainLanguage == true)
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<SYS_Language?> SetMainLanguageAsync(int languageId)
        {
            var target = await GetQueryable().FirstOrDefaultAsync(x => x.Id == languageId);
            if (target == null) return null;

            var currentMain = await GetQueryable()
                .Where(x => x.IsMainLanguage == true && x.Id != languageId)
                .ToListAsync();

            foreach (var lang in currentMain)
            {
                lang.IsMainLanguage = false;
            }

            target.IsMainLanguage = true;
            var updated = await UpdateMultipleAsync(currentMain.Concat(new[] { target }).ToList());
            return updated.FirstOrDefault(x => x.Id == languageId);
        }

        public async Task<SYS_Language> CreateOrGetLanguageAsync(string twoDigitCode, string? fourDigitCode = null, string? name = null)
        {
            if (string.IsNullOrWhiteSpace(twoDigitCode))
            {
                throw new ArgumentException("TwoDigitCode không được để trống", nameof(twoDigitCode));
            }

            var normalized = twoDigitCode.Trim();
            var existed = await GetQueryable()
                .OrderByDescending(x => x.Id)
                .FirstOrDefaultAsync(x => x.TwoDigitCode == normalized);

            if (existed != null) return existed;

            var created = new SYS_Language
            {
                TwoDigitCode = normalized,
                FourDigitCode = fourDigitCode,
                Name = name
            };

            return await CreateAsync(created);
        }
    }
}
