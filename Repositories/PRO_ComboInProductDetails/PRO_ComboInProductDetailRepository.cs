using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.PRO_ComboInProductDetails
{
    public interface IPRO_ComboInProductDetailRepository : IBaseRepository<PRO_ComboInProductDetail>
    {
        Task<List<PRO_ComboInProductDetail>> GetByComboIdAsync(int comboId);
    }

    public class PRO_ComboInProductDetailRepository : BaseRepository<PRO_ComboInProductDetail>, IPRO_ComboInProductDetailRepository
    {
        public PRO_ComboInProductDetailRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<PRO_ComboInProductDetail>> GetByComboIdAsync(int comboId)
        {
            return GetQueryable()
                .Where(x => x.ComboId == comboId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }
    }
}

