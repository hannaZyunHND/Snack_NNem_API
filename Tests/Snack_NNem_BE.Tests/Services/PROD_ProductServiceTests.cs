using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.PROD_Products;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class PROD_ProductServiceTests
    {
        private static IFormFile CreateFakeFormFile(string fileName)
        {
            var bytes = "fake"u8.ToArray();
            var ms = new MemoryStream(bytes);
            return new FormFile(ms, 0, ms.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };
        }

        [Fact]
        public async Task CreateWithFileAndListCategoryAsync_CreatesProduct_AndLinksCategories()
        {
            using var fx = new SqliteDbFixture();

            var productRepo = new BaseRepository<PROD_Product>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productInCategoryRepo = new BaseRepository<PRO_ProductInCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productTranslatorRepo = new BaseRepository<PRO_Product_Translator>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/prod/avatar.png" }
                });
            uploadMock
                .Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO> { new() { Success = true, ImageUrl = "/prod/g1.jpg" } }
                    }
                });

            var svc = new PROD_ProductService(productRepo, productInCategoryRepo, productTranslatorRepo, uploadMock.Object);
            var result = await svc.CreateWithFileAndListCategoryAsync(new PROD_ProductCreateWithFileAndListCategoryRequestDTO
            {
                Name = "Product A",
                avatarFile = CreateFakeFormFile("a.png"),
                galleryFiles = new List<IFormFile> { CreateFakeFormFile("g1.jpg") },
                CategoryIds = new List<int> { 2, 3 }
            });

            Assert.NotNull(result.Product);
            Assert.Equal("/prod/avatar.png", result.Product!.pathAvatar);
            Assert.Equal(2, result.CategoryIds.Count);

            var links = fx.DbContext.PRO_ProductInCategories.Where(x => x.ProductId == result.Product.Id).ToList();
            Assert.Equal(2, links.Count);
            Assert.Contains(links, x => x.CategoryId == 2);
            Assert.Contains(links, x => x.CategoryId == 3);
        }

        [Fact]
        public async Task UpdateWithFileAndListCategoryAsync_ReplacesCategoryLinks_AndKeepsAvatarWhenNoNewFile()
        {
            using var fx = new SqliteDbFixture();

            var productRepo = new BaseRepository<PROD_Product>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productInCategoryRepo = new BaseRepository<PRO_ProductInCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productTranslatorRepo = new BaseRepository<PRO_Product_Translator>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await productRepo.CreateAsync(new PROD_Product
            {
                Name = "Seed",
                pathAvatar = "/old/avatar.png",
                pathGalleryArray = "[\"/old/g1.jpg\"]"
            });
            await productInCategoryRepo.CreateMultipleAsync(new List<PRO_ProductInCategory>
            {
                new() { ProductId = seed.Id, CategoryId = 10, IsMainCategory = true }
            });

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO> { new() { Success = true, ImageUrl = "/new/g2.jpg" } }
                    }
                });

            var svc = new PROD_ProductService(productRepo, productInCategoryRepo, productTranslatorRepo, uploadMock.Object);
            var updated = await svc.UpdateWithFileAndListCategoryAsync(new PROD_ProductUpdateWithFileAndListCategoryRequestDTO
            {
                Id = seed.Id,
                Name = "Updated",
                newerAvatar = null,
                currentGalleryArray = new List<string> { "/old/g1.jpg" },
                newerGallery = new List<IFormFile> { CreateFakeFormFile("g2.jpg") },
                CategoryIds = new List<int> { 99 }
            });

            Assert.NotNull(updated);
            Assert.Equal("/old/avatar.png", updated!.Product!.pathAvatar);
            Assert.Contains("/new/g2.jpg", updated.Product.pathGalleryArray);

            var links = fx.DbContext.PRO_ProductInCategories.Where(x => x.ProductId == seed.Id).ToList();
            Assert.Single(links);
            Assert.Equal(99, links[0].CategoryId);
        }

        [Fact]
        public async Task GetByIdWithListCategoryAsync_ReturnsCategoryIds()
        {
            using var fx = new SqliteDbFixture();

            var productRepo = new BaseRepository<PROD_Product>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productInCategoryRepo = new BaseRepository<PRO_ProductInCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productTranslatorRepo = new BaseRepository<PRO_Product_Translator>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var product = await productRepo.CreateAsync(new PROD_Product { Name = "P1" });
            await productInCategoryRepo.CreateMultipleAsync(new List<PRO_ProductInCategory>
            {
                new() { ProductId = product.Id, CategoryId = 5, IsMainCategory = true },
                new() { ProductId = product.Id, CategoryId = 6, IsMainCategory = false }
            });

            var uploadMock = new Mock<IUploadService>();
            var svc = new PROD_ProductService(productRepo, productInCategoryRepo, productTranslatorRepo, uploadMock.Object);
            var result = await svc.GetByIdWithListCategoryAsync(product.Id);

            Assert.NotNull(result);
            Assert.Equal(2, result!.CategoryIds.Count);
            Assert.Contains(5, result.CategoryIds);
            Assert.Contains(6, result.CategoryIds);
        }

        [Fact]
        public async Task CloneAsync_CreatesNewProduct_AndClonesTranslatorsWithSuffix()
        {
            using var fx = new SqliteDbFixture();

            var productRepo = new BaseRepository<PROD_Product>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productInCategoryRepo = new BaseRepository<PRO_ProductInCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var productTranslatorRepo = new BaseRepository<PRO_Product_Translator>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await productRepo.CreateAsync(new PROD_Product { Name = "Bánh", Url = "banh" });
            await productTranslatorRepo.CreateMultipleAsync(new List<PRO_Product_Translator>
            {
                new() { ProductId = seed.Id, LanguageId = 1, HeadingTitle = "Bánh ngon" },
                new() { ProductId = seed.Id, LanguageId = 2, HeadingTitle = "Good cake" }
            });

            var uploadMock = new Mock<IUploadService>();
            var svc = new PROD_ProductService(productRepo, productInCategoryRepo, productTranslatorRepo, uploadMock.Object);

            var cloned = await svc.CloneAsync(seed.Id);

            Assert.NotNull(cloned);
            Assert.NotNull(cloned!.Product);
            Assert.NotEqual(seed.Id, cloned.Product!.Id);
            Assert.Contains("clone", cloned.Product.Name ?? string.Empty);
            Assert.Contains("clone", cloned.Product.Url ?? string.Empty);

            Assert.Equal(2, cloned.Translators.Count);
            Assert.All(cloned.Translators, t =>
            {
                Assert.Equal(cloned.Product.Id, t.ProductId);
                Assert.Contains("clone", t.HeadingTitle ?? string.Empty);
            });
        }
    }
}

