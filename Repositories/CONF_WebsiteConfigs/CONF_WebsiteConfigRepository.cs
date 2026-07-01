using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CONF_WebsiteConfigs
{
    public interface ICONF_WebsiteConfigRepository : IBaseRepository<CONF_WebsiteConfig>
    {
    }

    public class CONF_WebsiteConfigRepository : BaseRepository<CONF_WebsiteConfig>, ICONF_WebsiteConfigRepository
    {
        public CONF_WebsiteConfigRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
