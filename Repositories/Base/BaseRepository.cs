using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Claims;

namespace Snack_NNem_BE.Repositories
{
    public interface IBaseRepository<T> where T : Base
    {
        IQueryable<T> GetQueryable();
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> CreateAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<T> SoftDeleteAsync(T entity);
        Task<T> HardDeleteAsync(T entity);
        Task<List<T>> CreateMultipleAsync(List<T> entities);
        Task<ApplicationUser> GetCurrentUsersAsync();
        Task<List<IdentityRole>> GetCurrentRolesAsync();
        Task<string> AutoGenerateCodeAsync(string prefix);
        Task<List<T>> UpdateMultipleAsync(List<T> entities);
        Task<List<T>> HardDeleteMultipleAsync(List<T> entities);
        Task<List<T>> SoftDeleteMultipleAsync(List<T> entities);

    }
    public class BaseRepository<T> : IBaseRepository<T> where T : Base
    {
        protected readonly ApplicationDbContext _context;
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly IHttpContextAccessor _httpContextAccessor;
        protected readonly IWebHostEnvironment _webHostEnvironment;

        public BaseRepository(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IWebHostEnvironment webHostEnvironment

        )
        {
            _context = context;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task<string> AutoGenerateCodeAsync(string prefix)
        {
            // Đếm số lượng entity đã tồn tại trong DbSet
            var count = await _context.Set<T>().CountAsync();

            // Tăng số đếm lên 1 và format thành chuỗi có 6 chữ số, thêm tiền tố prefix
            var generatedCode = $"{prefix}_{(count + 1).ToString("D6")}";

            // Trả về chuỗi kết quả
            return generatedCode;
        }

        public async Task<T> CreateAsync(T entity)
        {
            entity.CreatedDate = DateTime.UtcNow;

            var currenUser = await GetCurrentUsersAsync();
            if (currenUser != null)
            {
                entity.CreatedByUsername = currenUser.UserName;
                entity.CreatedById = currenUser.Id;
            }

            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();

            return entity;
        }

        public async Task<List<T>> CreateMultipleAsync(List<T> entities)
        {
            var result = new List<T>();
            var currenUser = await GetCurrentUsersAsync();
            foreach (var entity in entities)
            {
                entity.CreatedDate = DateTime.UtcNow;
                if (currenUser != null)
                {
                    entity.CreatedByUsername = currenUser.UserName;
                    entity.CreatedById = currenUser.Id;
                }
                await _context.Set<T>().AddAsync(entity);
                result.Add(entity);
            }
            await _context.SaveChangesAsync();
            return result;
        }

        public Task<List<T>> GetAllAsync()
        {
            return _context.Set<T>().Where(r => r.IsDeleted != true).ToListAsync();
        }

        public Task<T> GetByIdAsync(int id)
        {
            var result = _context.Set<T>().Where(r => r.Id == id && r.IsDeleted != true).FirstOrDefaultAsync();
            return result;
        }


        public virtual async Task<ApplicationUser> GetCurrentUsersAsync()
        {
            try
            {
                var principal = _httpContextAccessor.HttpContext?.User;
                if (principal == null)
                {
                    return null;
                }

                var isAuthenticated = principal.Identity?.IsAuthenticated ?? false;
                if (!isAuthenticated)
                {
                    return null;
                }

                var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? principal.FindFirstValue("sub");
                if (!string.IsNullOrEmpty(userId))
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        return user;
                    }
                }
                return null;
            }
            catch (Exception)
            {
                // Trả về null nếu có lỗi (như background service không có HttpContext)
                return null;
            }
        }

        public virtual async Task<List<IdentityRole>> GetCurrentRolesAsync()
        {
            try
            {
                var user = await GetCurrentUsersAsync();
                if (user == null) return new List<IdentityRole>();

                var roles = await _userManager.GetRolesAsync(user);
                var roleIds = _context.Roles.Where(r => roles.Contains(r.Name)).Select(r => r.Id).ToList();
                return await _context.Roles.Where(r => roleIds.Contains(r.Id)).ToListAsync();
            }
            catch (Exception)
            {

                return null;
            }

        }


        public IQueryable<T> GetQueryable()
        {
            return _context.Set<T>().Where(r => r.IsDeleted != true).AsQueryable();

        }

        public async Task<T> HardDeleteAsync(T entity)
        {
            var infected = _context.Set<T>().Find(entity.Id);
            if (infected == null) return null;
            _context.Set<T>().Remove(infected);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> SoftDeleteAsync(T entity)
        {
            var infected = _context.Set<T>().Find(entity.Id);
            if (infected == null) return null;
            infected.IsDeleted = true;
            infected.DeletedDate = DateTime.UtcNow;
            var currentUser = await GetCurrentUsersAsync();
            if (currentUser != null)
            {
                infected.DeletedById = currentUser.Id;
                infected.DeletedByUsername = currentUser.UserName;
            }

            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            var existing = await _context.Set<T>().FindAsync(entity.Id);
            if (existing == null) return null;

            var currentUser = await GetCurrentUsersAsync();
            entity.LastUpdatedDate = DateTime.UtcNow;
            if (currentUser != null)
            {
                entity.LastUpdatedById = currentUser.Id;
                entity.LastUpdatedByUsername = currentUser.UserName;
            }

            _context.Entry(existing).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();

            return existing;
        }
        public async Task<List<T>> UpdateMultipleAsync(List<T> entities)
        {
            // Ép sang list để dùng nhiều lần
            var entityList = entities;
            // Lấy hết Id cần update
            var ids = entityList.Select(x => x.Id).ToList();

            // Query 1 lần lấy toàn bộ record hiện đang có trong DB
            var existingList = await _context.Set<T>()
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            // Lấy user + thời gian 1 lần
            var currentUser = await GetCurrentUsersAsync();
            var now = DateTime.UtcNow;

            foreach (var entity in entityList)
            {
                var existing = existingList.FirstOrDefault(x => x.Id == entity.Id);
                if (existing == null) continue; // Không tìm thấy thì bỏ qua

                // Set audit field
                entity.LastUpdatedDate = now;
                if (currentUser != null)
                {
                    entity.LastUpdatedById = currentUser.Id;
                    entity.LastUpdatedByUsername = currentUser.UserName;
                }

                // Copy value từ entity vào existing
                _context.Entry(existing).CurrentValues.SetValues(entity);
            }

            // SaveChanges 1 lần cho cả batch
            await _context.SaveChangesAsync();

            return existingList;
        }

        public async Task<List<T>> HardDeleteMultipleAsync(List<T> entities)
        {
            _context.Set<T>().RemoveRange(entities);
            await _context.SaveChangesAsync();

            return entities;
        }

        public async Task<List<T>> SoftDeleteMultipleAsync(List<T> entities)
        {
            // Ép sang list để dùng nhiều lần
            var entityList = entities;
            // Lấy hết Id cần update
            var ids = entityList.Select(x => x.Id).ToList();

            // Query 1 lần lấy toàn bộ record hiện đang có trong DB
            var existingList = await _context.Set<T>()
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            // Lấy user + thời gian 1 lần
            var currentUser = await GetCurrentUsersAsync();
            var now = DateTime.UtcNow;

            foreach (var entity in entityList)
            {
                var existing = existingList.FirstOrDefault(x => x.Id == entity.Id);
                if (existing == null) continue; // Không tìm thấy thì bỏ qua

                // Set audit field

                entity.IsDeleted = true;
                if (currentUser != null)
                {
                    entity.DeletedById = currentUser.Id;
                    entity.DeletedByUsername = currentUser.UserName;
                }


                // Copy value từ entity vào existing
                _context.Entry(existing).CurrentValues.SetValues(entity);
            }

            // SaveChanges 1 lần cho cả batch
            await _context.SaveChangesAsync();

            return existingList;
        }

    }
}
