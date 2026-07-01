using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CUS_CustomerPoint_Transactions
{
    public interface ICUS_CustomerPoint_TransactionRepository : IBaseRepository<CUS_CustomerPoint_Transaction>
    {
    }

    public class CUS_CustomerPoint_TransactionRepository : BaseRepository<CUS_CustomerPoint_Transaction>, ICUS_CustomerPoint_TransactionRepository
    {
        public CUS_CustomerPoint_TransactionRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
