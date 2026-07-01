using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.VOU_VoucherGroups
{
    public interface IVOU_VoucherGroupRepository : IBaseRepository<VOU_VoucherGroup>
    {
    }

    public class VOU_VoucherGroupRepository : BaseRepository<VOU_VoucherGroup>, IVOU_VoucherGroupRepository
    {
        public VOU_VoucherGroupRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
