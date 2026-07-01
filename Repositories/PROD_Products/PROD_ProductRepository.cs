using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PROD_Products
{
    public interface IPROD_ProductRepository : IBaseRepository<PROD_Product>
    {
    }

    public class PROD_ProductRepository : BaseRepository<PROD_Product>, IPROD_ProductRepository
    {
        public PROD_ProductRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }
    }
}
