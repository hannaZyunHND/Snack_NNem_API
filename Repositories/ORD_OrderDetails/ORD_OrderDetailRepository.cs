using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.ORD_OrderDetails
{
    public interface IORD_OrderDetailRepository : IBaseRepository<ORD_OrderDetail>
    {
    }

    public class ORD_OrderDetailRepository : BaseRepository<ORD_OrderDetail>, IORD_OrderDetailRepository
    {
        public ORD_OrderDetailRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
