using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CUS_Customers
{
    public interface ICUS_CustomerRepository : IBaseRepository<CUS_Customer>
    {
    }

    public class CUS_CustomerRepository : BaseRepository<CUS_Customer>, ICUS_CustomerRepository
    {
        public CUS_CustomerRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
