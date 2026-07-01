using Microsoft.AspNetCore.Http;
using Moq;
using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.PRO_ComboInProducts;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.PRO_ComboInProductDetails;
using Snack_NNem_BE.Repositories.PRO_ComboInProducts;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class PRO_ComboInProductServiceTests
    {
        private static IFormFile BuildFakeFile(string fileName = "img.png", string contentType = "image/png")
        {
            var bytes = new byte[] { 1, 2, 3, 4 };
            var stream = new MemoryStream(bytes);
            return new FormFile(stream, 0, bytes.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = contentType
            };
        }

        [Fact]
        public async Task CreateWithFileAndListDetailAsync_SavesGalleryArray_AndCreatesDetails()
        {
            using var fx = new SqliteDbFixture();

            var comboRepo = new PRO_ComboInProductRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var detailRepo = new PRO_ComboInProductDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    StatusCode = 200,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO>
                        {
                            new UploadSingleResponseDTO { Success = true, ImageUrl = "/u/1.png" },
                            new UploadSingleResponseDTO { Success = true, ImageUrl = "/u/2.png" }
                        }
                    }
                });

            var service = new PRO_ComboInProductService(comboRepo, detailRepo, uploadMock.Object);

            var created = await service.CreateWithFileAndListDetailAsync(new PRO_ComboInProductCreateWithFileAndListDetailRequestDTO
            {
                Name = "Combo A",
                ProductId = 99,
                galleryFiles = new List<IFormFile> { BuildFakeFile(), BuildFakeFile("2.png") },
                Details = new List<PRO_ComboInProductDetailItemDTO>
                {
                    new PRO_ComboInProductDetailItemDTO { ProductItemId = 1, Quantity = 2, DefaultPrice = 100m, DiscountPrice = 90m, PriceAsCustomerPoint = 10m },
                    new PRO_ComboInProductDetailItemDTO { ProductItemId = 2, Quantity = 1, DefaultPrice = 50m, DiscountPrice = null, PriceAsCustomerPoint = 5m }
                }
            }, CancellationToken.None);

            Assert.NotNull(created);
            var arr = JsonConvert.DeserializeObject<List<string>>(created.pathGalleryArray ?? "[]") ?? new List<string>();
            Assert.Equal(2, arr.Count);
            Assert.Contains("/u/1.png", arr);

            Assert.Equal(2, fx.DbContext.PRO_ComboInProductDetails.Count(x => x.ComboId == created.Id && x.IsDeleted != true));
            var d1 = fx.DbContext.PRO_ComboInProductDetails.Single(x => x.ComboId == created.Id && x.ProductItemId == 1);
            Assert.Equal(100m, d1.DefaultPrice);
            Assert.Equal(90m, d1.DiscountPrice);
            Assert.Equal(10m, d1.PriceAsCustomerPoint);
        }

        [Fact]
        public async Task UpdateWithFileAndListDetailAsync_MergesGallery_AndReplacesDetails()
        {
            using var fx = new SqliteDbFixture();

            var combo = new PRO_ComboInProduct
            {
                Name = "Combo A",
                ProductId = 99,
                pathGalleryArray = JsonConvert.SerializeObject(new List<string> { "/old/1.png" }),
                IsDeleted = false
            };
            fx.DbContext.PRO_ComboInProducts.Add(combo);
            await fx.DbContext.SaveChangesAsync();

            fx.DbContext.PRO_ComboInProductDetails.AddRange(
                new PRO_ComboInProductDetail { ComboId = combo.Id, ProductItemId = 1, Quantity = 1, DefaultPrice = 1, IsDeleted = false },
                new PRO_ComboInProductDetail { ComboId = combo.Id, ProductItemId = 2, Quantity = 1, DefaultPrice = 2, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var comboRepo = new PRO_ComboInProductRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var detailRepo = new PRO_ComboInProductDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    StatusCode = 200,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO>
                        {
                            new UploadSingleResponseDTO { Success = true, ImageUrl = "/new/1.png" }
                        }
                    }
                });

            var service = new PRO_ComboInProductService(comboRepo, detailRepo, uploadMock.Object);

            var updated = await service.UpdateWithFileAndListDetailAsync(new PRO_ComboInProductUpdateWithFileAndListDetailRequestDTO
            {
                Id = combo.Id,
                currentGalleryArray = new List<string> { "/old/1.png", "/old/2.png" },
                newerGallery = new List<IFormFile> { BuildFakeFile("n.png") },
                Details = new List<PRO_ComboInProductDetailItemDTO>
                {
                    new PRO_ComboInProductDetailItemDTO { ProductItemId = 3, Quantity = 5, DefaultPrice = 200m, DiscountPrice = 180m, PriceAsCustomerPoint = 20m }
                }
            }, CancellationToken.None);

            Assert.NotNull(updated);
            var arr = JsonConvert.DeserializeObject<List<string>>(updated!.pathGalleryArray ?? "[]") ?? new List<string>();
            Assert.Equal(3, arr.Count);
            Assert.Contains("/new/1.png", arr);

            // Old details must be soft-deleted; new details created
            Assert.Equal(2, fx.DbContext.PRO_ComboInProductDetails.Count(x => x.ComboId == combo.Id && x.IsDeleted == true));
            Assert.Equal(1, fx.DbContext.PRO_ComboInProductDetails.Count(x => x.ComboId == combo.Id && x.IsDeleted != true));
            var active = fx.DbContext.PRO_ComboInProductDetails.Single(x => x.ComboId == combo.Id && x.IsDeleted != true);
            Assert.Equal(3, active.ProductItemId);
            Assert.Equal(200m, active.DefaultPrice);
            Assert.Equal(180m, active.DiscountPrice);
            Assert.Equal(20m, active.PriceAsCustomerPoint);
        }

        [Fact]
        public async Task CreateWithFileAndListDetailAsync_ThrowsComboDuplicate_WhenSameProductItemSetExistsForProduct()
        {
            using var fx = new SqliteDbFixture();

            var existingCombo = new PRO_ComboInProduct
            {
                Name = "Existing",
                ProductId = 100,
                IsDeleted = false
            };
            fx.DbContext.PRO_ComboInProducts.Add(existingCombo);
            await fx.DbContext.SaveChangesAsync();

            fx.DbContext.PRO_ComboInProductDetails.AddRange(
                new PRO_ComboInProductDetail { ComboId = existingCombo.Id, ProductItemId = 1, Quantity = 1, IsDeleted = false },
                new PRO_ComboInProductDetail { ComboId = existingCombo.Id, ProductItemId = 2, Quantity = 1, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var comboRepo = new PRO_ComboInProductRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var detailRepo = new PRO_ComboInProductDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var uploadMock = new Mock<IUploadService>();
            var service = new PRO_ComboInProductService(comboRepo, detailRepo, uploadMock.Object);

            await Assert.ThrowsAsync<ComboDuplicateProductItemsException>(() =>
                service.CreateWithFileAndListDetailAsync(new PRO_ComboInProductCreateWithFileAndListDetailRequestDTO
                {
                    Name = "Dup",
                    ProductId = 100,
                    Details = new List<PRO_ComboInProductDetailItemDTO>
                    {
                        new PRO_ComboInProductDetailItemDTO { ProductItemId = 2, Quantity = 1 },
                        new PRO_ComboInProductDetailItemDTO { ProductItemId = 1, Quantity = 99 }
                    }
                }, CancellationToken.None));

            uploadMock.Verify(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()), Times.Never);
            Assert.Equal(0, fx.DbContext.PRO_ComboInProducts.Count(x => x.Name == "Dup"));
        }

        [Fact]
        public async Task UpdateWithFileAndListDetailAsync_ThrowsComboDuplicate_WhenAnotherComboAlreadyHasSameProductItemSet()
        {
            using var fx = new SqliteDbFixture();

            var comboA = new PRO_ComboInProduct { Name = "A", ProductId = 200, IsDeleted = false };
            var comboB = new PRO_ComboInProduct { Name = "B", ProductId = 200, IsDeleted = false };
            fx.DbContext.PRO_ComboInProducts.AddRange(comboA, comboB);
            await fx.DbContext.SaveChangesAsync();

            fx.DbContext.PRO_ComboInProductDetails.AddRange(
                new PRO_ComboInProductDetail { ComboId = comboA.Id, ProductItemId = 10, Quantity = 1, IsDeleted = false },
                new PRO_ComboInProductDetail { ComboId = comboA.Id, ProductItemId = 20, Quantity = 1, IsDeleted = false },
                new PRO_ComboInProductDetail { ComboId = comboB.Id, ProductItemId = 30, Quantity = 1, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var comboRepo = new PRO_ComboInProductRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var detailRepo = new PRO_ComboInProductDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var uploadMock = new Mock<IUploadService>();
            var service = new PRO_ComboInProductService(comboRepo, detailRepo, uploadMock.Object);

            await Assert.ThrowsAsync<ComboDuplicateProductItemsException>(() =>
                service.UpdateWithFileAndListDetailAsync(new PRO_ComboInProductUpdateWithFileAndListDetailRequestDTO
                {
                    Id = comboB.Id,
                    ProductId = 200,
                    Details = new List<PRO_ComboInProductDetailItemDTO>
                    {
                        new PRO_ComboInProductDetailItemDTO { ProductItemId = 20, Quantity = 1 },
                        new PRO_ComboInProductDetailItemDTO { ProductItemId = 10, Quantity = 1 }
                    }
                }, CancellationToken.None));
        }

        [Fact]
        public async Task UpdateWithFileAndListDetailAsync_AllowsSameProductItemSet_WhenUpdatingSameCombo()
        {
            using var fx = new SqliteDbFixture();

            var combo = new PRO_ComboInProduct { Name = "Only", ProductId = 300, IsDeleted = false };
            fx.DbContext.PRO_ComboInProducts.Add(combo);
            await fx.DbContext.SaveChangesAsync();

            fx.DbContext.PRO_ComboInProductDetails.AddRange(
                new PRO_ComboInProductDetail { ComboId = combo.Id, ProductItemId = 5, Quantity = 1, IsDeleted = false },
                new PRO_ComboInProductDetail { ComboId = combo.Id, ProductItemId = 6, Quantity = 1, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var comboRepo = new PRO_ComboInProductRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var detailRepo = new PRO_ComboInProductDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );
            var uploadMock = new Mock<IUploadService>();
            var service = new PRO_ComboInProductService(comboRepo, detailRepo, uploadMock.Object);

            var updated = await service.UpdateWithFileAndListDetailAsync(new PRO_ComboInProductUpdateWithFileAndListDetailRequestDTO
            {
                Id = combo.Id,
                Name = "Only2",
                ProductId = 300,
                Details = new List<PRO_ComboInProductDetailItemDTO>
                {
                    new PRO_ComboInProductDetailItemDTO { ProductItemId = 6, Quantity = 2 },
                    new PRO_ComboInProductDetailItemDTO { ProductItemId = 5, Quantity = 3 }
                }
            }, CancellationToken.None);

            Assert.NotNull(updated);
            Assert.Equal("Only2", updated!.Name);
        }
    }
}

