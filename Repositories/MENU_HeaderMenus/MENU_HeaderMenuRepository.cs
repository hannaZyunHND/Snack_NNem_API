using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.MENU_HeaderMenus
{
    public interface IMENU_HeaderMenuRepository : IBaseRepository<MENU_HeaderMenu>
    {
    }

    public class MENU_HeaderMenuRepository : BaseRepository<MENU_HeaderMenu>, IMENU_HeaderMenuRepository
    {
        public MENU_HeaderMenuRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}

