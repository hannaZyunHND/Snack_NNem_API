using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.PRO_ComboInProducts;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.PRO_ComboInProductDetails;
using Snack_NNem_BE.Repositories.PRO_ComboInProducts;

namespace Snack_NNem_BE.Services.CMS
{
    public interface IPRO_ComboInProductService
    {
        Task<PRO_ComboInProduct> CreateWithFileAndListDetailAsync(PRO_ComboInProductCreateWithFileAndListDetailRequestDTO request, CancellationToken cancellationToken);
        Task<PRO_ComboInProduct?> UpdateWithFileAndListDetailAsync(PRO_ComboInProductUpdateWithFileAndListDetailRequestDTO request, CancellationToken cancellationToken);
        Task<PRO_ComboInProductWithListDetailResponseDTO?> GetByIdWithListDetailAsync(int id);
    }

    public class PRO_ComboInProductService : IPRO_ComboInProductService
    {
        private readonly IPRO_ComboInProductRepository _comboRepository;
        private readonly IPRO_ComboInProductDetailRepository _comboDetailRepository;
        private readonly IUploadService _uploadService;

        public PRO_ComboInProductService(
            IPRO_ComboInProductRepository comboRepository,
            IPRO_ComboInProductDetailRepository comboDetailRepository,
            IUploadService uploadService)
        {
            _comboRepository = comboRepository;
            _comboDetailRepository = comboDetailRepository;
            _uploadService = uploadService;
        }

        public async Task<PRO_ComboInProduct> CreateWithFileAndListDetailAsync(PRO_ComboInProductCreateWithFileAndListDetailRequestDTO request, CancellationToken cancellationToken)
        {
            await EnsureNoDuplicateComboProductItemsAsync(request.ProductId, request.Details, excludeComboId: null);

            var created = new PRO_ComboInProduct
            {
                Name = request.Name,
                Url = request.Url,
                ProductId = request.ProductId,
                DefaultPrice = request.DefaultPrice,
                DiscountPrice = request.DiscountPrice,
                PriceAsCustomerPoint = request.PriceAsCustomerPoint,
                IsActive = request.IsActive
            };

            var galleryPaths = new List<string>();
            if (request.galleryFiles?.Any() == true)
            {
                var uploaded = await _uploadService.UploadMultipleAsync(request.galleryFiles, cancellationToken);
                if (uploaded.Success == true)
                {
                    galleryPaths = uploaded.Data?.Items?
                        .Select(x => x.ImageUrl)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x!)
                        .ToList() ?? new List<string>();
                }
            }
            created.pathGalleryArray = JsonConvert.SerializeObject(galleryPaths);

            created = await _comboRepository.CreateAsync(created);

            await ReplaceComboDetailsAsync(created.Id, request.Details);
            return created;
        }

        public async Task<PRO_ComboInProduct?> UpdateWithFileAndListDetailAsync(PRO_ComboInProductUpdateWithFileAndListDetailRequestDTO request, CancellationToken cancellationToken)
        {
            var target = await _comboRepository.GetByIdAsync(request.Id);
            if (target == null) return null;

            var scopeProductId = request.ProductId ?? target.ProductId;
            await EnsureNoDuplicateComboProductItemsAsync(scopeProductId, request.Details, excludeComboId: request.Id);

            target.Name = request.Name;
            target.Url = request.Url;
            target.ProductId = request.ProductId;
            target.DefaultPrice = request.DefaultPrice;
            target.DiscountPrice = request.DiscountPrice;
            target.PriceAsCustomerPoint = request.PriceAsCustomerPoint;
            target.IsActive = request.IsActive;

            var merged = new List<string>();
            if (request.currentGalleryArray?.Any() == true)
            {
                merged.AddRange(request.currentGalleryArray.Where(x => !string.IsNullOrWhiteSpace(x)));
            }

            if (request.newerGallery?.Any() == true)
            {
                var uploaded = await _uploadService.UploadMultipleAsync(request.newerGallery, cancellationToken);
                if (uploaded.Success == true)
                {
                    var newPaths = uploaded.Data?.Items?
                        .Select(x => x.ImageUrl)
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Select(x => x!)
                        .ToList() ?? new List<string>();
                    merged.AddRange(newPaths);
                }
            }

            target.pathGalleryArray = JsonConvert.SerializeObject(merged);
            target = await _comboRepository.UpdateAsync(target);

            await ReplaceComboDetailsAsync(target.Id, request.Details);
            return target;
        }

        public async Task<PRO_ComboInProductWithListDetailResponseDTO?> GetByIdWithListDetailAsync(int id)
        {
            var combo = await _comboRepository.GetByIdAsync(id);
            if (combo == null) return null;

            var details = await _comboDetailRepository.GetByComboIdAsync(id);
            return new PRO_ComboInProductWithListDetailResponseDTO
            {
                Combo = combo,
                Details = details.Cast<object>().ToList()
            };
        }

        /// <summary>
        /// Cùng một sản phẩm cha (<paramref name="productId"/>): không cho hai combo có cùng đúng bộ ProductItemId
        /// (so sánh danh sách đã sắp xếp, gồm cả trùng lặp nếu có nhiều dòng cùng mã).
        /// </summary>
        private async Task EnsureNoDuplicateComboProductItemsAsync(int? productId, List<PRO_ComboInProductDetailItemDTO>? details, int? excludeComboId)
        {
            if (productId == null)
            {
                return;
            }

            var incomingKeys = NormalizeProductItemIdList(details);
            if (incomingKeys.Count == 0)
            {
                return;
            }

            var combos = await _comboRepository.GetByProductIdAsync(productId.Value);
            foreach (var combo in combos)
            {
                if (excludeComboId != null && combo.Id == excludeComboId.Value)
                {
                    continue;
                }

                var rows = await _comboDetailRepository.GetByComboIdAsync(combo.Id);
                var existingKeys = rows
                    .Where(x => x.ProductItemId != null)
                    .Select(x => x.ProductItemId!.Value)
                    .OrderBy(x => x)
                    .ToList();

                if (incomingKeys.SequenceEqual(existingKeys))
                {
                    throw new ComboDuplicateProductItemsException();
                }
            }
        }

        private static List<int> NormalizeProductItemIdList(List<PRO_ComboInProductDetailItemDTO>? details)
        {
            return details?
                .Where(x => x.ProductItemId != null)
                .Select(x => x.ProductItemId!.Value)
                .OrderBy(x => x)
                .ToList() ?? new List<int>();
        }

        private async Task ReplaceComboDetailsAsync(int comboId, List<PRO_ComboInProductDetailItemDTO>? details)
        {
            var existed = await _comboDetailRepository.GetByComboIdAsync(comboId);
            if (existed.Any())
            {
                foreach (var item in existed)
                {
                    item.IsDeleted = true;
                }
                await _comboDetailRepository.UpdateMultipleAsync(existed);
            }

            var incoming = details ?? new List<PRO_ComboInProductDetailItemDTO>();
            var toCreate = incoming
                .Where(x => x.ProductItemId != null)
                .Select(x => new PRO_ComboInProductDetail
                {
                    ComboId = comboId,
                    ProductItemId = x.ProductItemId,
                    Quantity = x.Quantity,
                    DefaultPrice = x.DefaultPrice,
                    DiscountPrice = x.DiscountPrice,
                    PriceAsCustomerPoint = x.PriceAsCustomerPoint
                })
                .ToList();

            if (toCreate.Any())
            {
                await _comboDetailRepository.CreateMultipleAsync(toCreate);
            }
        }
    }
}

