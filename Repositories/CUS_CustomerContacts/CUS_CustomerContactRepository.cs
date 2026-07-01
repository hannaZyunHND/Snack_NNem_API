using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CUS_CustomerContacts
{
    public interface ICUS_CustomerContactRepository : IBaseRepository<CUS_CustomerContact>
    {
    }

    public class CUS_CustomerContactRepository : BaseRepository<CUS_CustomerContact>, ICUS_CustomerContactRepository
    {
        public CUS_CustomerContactRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
