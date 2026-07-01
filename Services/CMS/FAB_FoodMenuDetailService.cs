using Snack_NNem_BE.DTOs.CMS.FAB_FoodMenuDetails;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.FAB_FoodMenuDetails;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IFAB_FoodMenuDetailService
    {
        /// <summary>
        /// Đồng bộ chi tiết menu: có trong request thì giữ (update nếu có Id), không có trong request thì soft-delete;
        /// dòng mới (không Id) thì tạo khi có ProductId.
        /// </summary>
        Task<List<FAB_FoodMenuDetail>> MergeMenuAsync(int menuId, List<FAB_FoodMenuDetailMergeItemDTO>? items);
    }

    public class FAB_FoodMenuDetailService : IFAB_FoodMenuDetailService
    {
        private readonly IFAB_FoodMenuDetailRepository _detailRepository;

        public FAB_FoodMenuDetailService(IFAB_FoodMenuDetailRepository detailRepository)
        {
            _detailRepository = detailRepository;
        }

        public async Task<List<FAB_FoodMenuDetail>> MergeMenuAsync(int menuId, List<FAB_FoodMenuDetailMergeItemDTO>? items)
        {
            items ??= new List<FAB_FoodMenuDetailMergeItemDTO>();

            var existing = await _detailRepository.GetMenuDetailByFoodMenuIdAsync(menuId);
            var incomingIds = items
                .Where(x => x.Id.HasValue && x.Id.Value > 0)
                .Select(x => x.Id!.Value)
                .ToHashSet();

            var toRemove = existing.Where(x => !incomingIds.Contains(x.Id)).ToList();
            foreach (var row in toRemove)
            {
                await _detailRepository.SoftDeleteAsync(row);
            }

            foreach (var item in items)
            {
                if (item.Id.HasValue && item.Id.Value > 0)
                {
                    var row = await _detailRepository.GetByIdAsync(item.Id.Value);
                    if (row != null && row.FoodMenuId == menuId)
                    {
                        row.ProductId = item.ProductId ?? row.ProductId;
                        row.DisplayOrder = item.DisplayOrder ?? row.DisplayOrder;
                        row.IsActive = item.IsActive ?? row.IsActive;
                        await _detailRepository.UpdateAsync(row);
                    }
                    else if (item.ProductId != null)
                    {
                        await _detailRepository.CreateAsync(new FAB_FoodMenuDetail
                        {
                            FoodMenuId = menuId,
                            ProductId = item.ProductId,
                            DisplayOrder = item.DisplayOrder,
                            IsActive = item.IsActive
                        });
                    }
                }
                else if (item.ProductId != null)
                {
                    await _detailRepository.CreateAsync(new FAB_FoodMenuDetail
                    {
                        FoodMenuId = menuId,
                        ProductId = item.ProductId,
                        DisplayOrder = item.DisplayOrder,
                        IsActive = item.IsActive
                    });
                }
            }

            return await _detailRepository.GetMenuDetailByFoodMenuIdAsync(menuId);
        }
    }
}
