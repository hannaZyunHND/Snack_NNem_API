using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.ORD_Orders
{
    public interface IORD_OrderRepository : IBaseRepository<ORD_Order>
    {
    }

    public class ORD_OrderRepository : BaseRepository<ORD_Order>, IORD_OrderRepository
    {
        public ORD_OrderRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
