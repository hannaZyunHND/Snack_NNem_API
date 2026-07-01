using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.POST_Posts
{
    public interface IPOST_PostRepository : IBaseRepository<POST_Post>
    {
    }

    public class POST_PostRepository : BaseRepository<POST_Post>, IPOST_PostRepository
    {
        public POST_PostRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
