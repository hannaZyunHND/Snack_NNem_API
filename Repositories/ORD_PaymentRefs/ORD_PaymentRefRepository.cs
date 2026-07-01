using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.ORD_PaymentRefs
{
    public interface IORD_PaymentRefRepository : IBaseRepository<ORD_PaymentRef>
    {
    }

    public class ORD_PaymentRefRepository : BaseRepository<ORD_PaymentRef>, IORD_PaymentRefRepository
    {
        public ORD_PaymentRefRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
