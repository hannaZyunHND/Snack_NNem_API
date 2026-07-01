using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories
{
    public interface ISYS_ConfigRepository : IBaseRepository<SYS_Config>
    {
        Task<List<SYS_Config>> GetConfigsByTableAndGroupAsync(string configTable, string configGroup);
    }
    public class SYS_ConfigRepository : BaseRepository<SYS_Config>, ISYS_ConfigRepository
    {
        public SYS_ConfigRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment webHostEnvironment) : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public async Task<List<SYS_Config>> GetConfigsByTableAndGroupAsync(string configTable, string configGroup)
        {
            var response = await this.GetQueryable().Where(r => r.ConfigTable.ToLower().Equals(configTable.ToLower())).Where(r => r.ConfigGroup.ToLower().Equals(configGroup.ToLower())).ToListAsync();
            return response;
        }
    }
}
