using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PRO_ComboInProducts
{
    public interface IPRO_ComboInProductRepository : IBaseRepository<PRO_ComboInProduct>
    {
        Task<List<PRO_ComboInProduct>> GetByProductIdAsync(int productId);
    }

    public class PRO_ComboInProductRepository : BaseRepository<PRO_ComboInProduct>, IPRO_ComboInProductRepository
    {
        public PRO_ComboInProductRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<PRO_ComboInProduct>> GetByProductIdAsync(int productId)
        {
            return GetQueryable()
                .Where(x => x.ProductId == productId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }
    }
}

