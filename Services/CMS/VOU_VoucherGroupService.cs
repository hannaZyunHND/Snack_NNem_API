using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.DTOs.CMS.VOU_VoucherGroups;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.VOU_VoucherGroups;
using Snack_NNem_BE.Repositories.VOU_VoucherItems;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IVOU_VoucherGroupService
    {
        Task<VOU_VoucherGroupCreateWithItemsResponseDTO> CreateWithItemsAsync(VOU_VoucherGroupCreateWithItemsRequestDTO request, CancellationToken cancellationToken = default);
    }

    public class VOU_VoucherGroupService : IVOU_VoucherGroupService
    {
        private static readonly char[] VoucherCodeCharset = "ABCDEFGHIJKLMNOPQRSTUVWXYZ123456789".ToCharArray();
        private const int VoucherCodeLength = 8;
        private const int MaxCodeGenerationAttempts = 500;

        private readonly ApplicationDbContext _dbContext;
        private readonly IVOU_VoucherGroupRepository _groupRepository;
        private readonly IVOU_VoucherItemRepository _itemRepository;

        public VOU_VoucherGroupService(
            ApplicationDbContext dbContext,
            IVOU_VoucherGroupRepository groupRepository,
            IVOU_VoucherItemRepository itemRepository)
        {
            _dbContext = dbContext;
            _groupRepository = groupRepository;
            _itemRepository = itemRepository;
        }

        public async Task<VOU_VoucherGroupCreateWithItemsResponseDTO> CreateWithItemsAsync(VOU_VoucherGroupCreateWithItemsRequestDTO request, CancellationToken cancellationToken = default)
        {
            var quantity = request.QuantityItem ?? 0;
            if (quantity < 1)
            {
                throw new ArgumentException("QuantityItem phải >= 1 để CreateWithItems.", nameof(request));
            }

            var groupEntity = new VOU_VoucherGroup
            {
                Name = request.Name,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                PromotionCampaignId = request.PromotionCampaignId,
                QuantityItem = request.QuantityItem,
                TotalUsageLimit = request.TotalUsageLimit,
                LimitPerCustomer = request.LimitPerCustomer,
                DiscountType = request.DiscountType,
                DiscountValue = request.DiscountValue,
                MaxDiscountValueAsCash = request.MaxDiscountValueAsCash,
                IsActive = request.IsActive ?? true
            };

            var allowMultiple = quantity == 1;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var createdGroup = await _groupRepository.CreateAsync(groupEntity);
                var items = new List<VOU_VoucherItem>();

                for (var i = 0; i < quantity; i++)
                {
                    var code = await GenerateUniqueItemCodeAsync(cancellationToken);
                    var item = new VOU_VoucherItem
                    {
                        VoucherGroupId = createdGroup.Id,
                        ItemCode = code,
                        IsAllowMultipleUsed = allowMultiple,
                        IsShareToCustomer = false,
                        SharingMethod = null,
                        NumberOfUsed = 0,
                        IsActive = true
                    };
                    items.Add(await _itemRepository.CreateAsync(item));
                }

                await transaction.CommitAsync(cancellationToken);

                return new VOU_VoucherGroupCreateWithItemsResponseDTO
                {
                    VoucherGroup = createdGroup,
                    Items = items
                };
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }

        private async Task<string> GenerateUniqueItemCodeAsync(CancellationToken cancellationToken)
        {
            for (var attempt = 0; attempt < MaxCodeGenerationAttempts; attempt++)
            {
                var buffer = new char[VoucherCodeLength];
                for (var i = 0; i < VoucherCodeLength; i++)
                {
                    buffer[i] = VoucherCodeCharset[RandomNumberGenerator.GetInt32(VoucherCodeCharset.Length)];
                }

                var code = new string(buffer);
                if (!await _itemRepository.ItemCodeExistsAsync(code, cancellationToken))
                {
                    return code;
                }
            }

            throw new InvalidOperationException($"Không sinh được mã voucher duy nhất sau {MaxCodeGenerationAttempts} lần thử.");
        }
    }
}
