using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.SEO_Authors
{
    public interface ISEO_AuthorRepository : IBaseRepository<SEO_Author>
    {
    }

    public class SEO_AuthorRepository : BaseRepository<SEO_Author>, ISEO_AuthorRepository
    {
        public SEO_AuthorRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
