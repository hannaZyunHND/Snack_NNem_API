using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.DTOs.CMS.Common;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.CATE_PostCategories
{
    public interface ICATE_PostCategoryRepository : IBaseRepository<CATE_PostCategory>
    {
        Task<List<FlatTreeItemDTO>> GetFlatTreeAsync();
    }

    public class CATE_PostCategoryRepository : BaseRepository<CATE_PostCategory>, ICATE_PostCategoryRepository
    {
        public CATE_PostCategoryRepository(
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
