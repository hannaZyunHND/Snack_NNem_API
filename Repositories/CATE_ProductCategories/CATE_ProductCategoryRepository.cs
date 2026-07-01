using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.DTOs.CMS.Common;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CATE_ProductCategories
{
    public interface ICATE_ProductCategoryRepository : IBaseRepository<CATE_ProductCategory>
    {
        Task<List<FlatTreeItemDTO>> GetFlatTreeAsync();
    }

    public class CATE_ProductCategoryRepository : BaseRepository<CATE_ProductCategory>, ICATE_ProductCategoryRepository
    {
        public CATE_ProductCategoryRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<List<FlatTreeItemDTO>> GetFlatTreeAsync()
        {
            return GetQueryable()
                .Select(x => new FlatTreeItemDTO
                {
                    Id = x.Id,
                    ParentId = x.ParentId,
                    Label = x.Name
                })
                .ToListAsync();
        }
    }
}
