using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.VOU_VoucherUsedTransactions
{
    public interface IVOU_VoucherUsedTransactionRepository : IBaseRepository<VOU_VoucherUsedTransaction>
    {
    }

    public class VOU_VoucherUsedTransactionRepository : BaseRepository<VOU_VoucherUsedTransaction>, IVOU_VoucherUsedTransactionRepository
    {
        public VOU_VoucherUsedTransactionRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
