using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Repositories.VOU_VoucherItems
{
    public interface IVOU_VoucherItemRepository : IBaseRepository<VOU_VoucherItem>
    {
        Task<bool> ItemCodeExistsAsync(string itemCode, CancellationToken cancellationToken = default);

        Task<List<VOU_VoucherItem>> GetByVoucherGroupIdAsync(int voucherGroupId, CancellationToken cancellationToken = default);
    }

    public class VOU_VoucherItemRepository : BaseRepository<VOU_VoucherItem>, IVOU_VoucherItemRepository
    {
        public VOU_VoucherItemRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment)
            : base(context, userManager, httpContextAccessor, webHostEnvironment)
        {
        }

        public Task<bool> ItemCodeExistsAsync(string itemCode, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(itemCode))
            {
                return Task.FromResult(false);
            }

            var normalized = itemCode.Trim();
            return GetQueryable().AnyAsync(x => x.ItemCode == normalized, cancellationToken);
        }

        public Task<List<VOU_VoucherItem>> GetByVoucherGroupIdAsync(int voucherGroupId, CancellationToken cancellationToken = default)
        {
            return GetQueryable()
                .Where(x => x.VoucherGroupId == voucherGroupId)
                .OrderBy(x => x.Id)
                .ToListAsync(cancellationToken);
        }
    }
}
