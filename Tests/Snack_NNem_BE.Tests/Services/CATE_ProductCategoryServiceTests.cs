using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.CATE_ProductCategories;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class CATE_ProductCategoryServiceTests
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
        public async Task CreateWithFileAsync_UploadsSingleAndArrayPaths()
        {
            using var fx = new SqliteDbFixture();
            var baseRepo = new BaseRepository<CATE_ProductCategory>(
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
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/single/path.png" }
                });
            uploadMock
                .Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO>
                        {
                            new() { Success = true, ImageUrl = "/gallery/1.jpg" },
                            new() { Success = true, ImageUrl = "/gallery/2.jpg" }
                        }
                    }
                });

            var svc = new CATE_ProductCategoryService(baseRepo, uploadMock.Object);
            var created = await svc.CreateWithFileAsync(new CATE_ProductCategoryCreateWithFileRequestDTO
            {
                Name = "Drink",
                menuIconFile = CreateFakeFormFile("menu.png"),
                avatarIconFile = CreateFakeFormFile("avatar.png"),
                backgroundFile = CreateFakeFormFile("bg.png"),
                galleryFiles = new List<IFormFile> { CreateFakeFormFile("1.jpg"), CreateFakeFormFile("2.jpg") }
            });

            Assert.NotNull(created);
            Assert.Equal("/single/path.png", created.pathMenuIcon);
            Assert.Equal("/single/path.png", created.pathAvatarIcon);
            Assert.Equal("/single/path.png", created.pathBackground);
            Assert.Contains("/gallery/1.jpg", created.pathGalleryArray);
            Assert.Contains("/gallery/2.jpg", created.pathGalleryArray);
        }

        [Fact]
        public async Task UpdateWithFileAsync_ReplaceSinglePaths_AndMergeGallery()
        {
            using var fx = new SqliteDbFixture();
            var baseRepo = new BaseRepository<CATE_ProductCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await baseRepo.CreateAsync(new CATE_ProductCategory
            {
                Name = "Food",
                pathMenuIcon = "/old/menu.png",
                pathAvatarIcon = "/old/avatar.png",
                pathBackground = "/old/bg.png",
                pathGalleryArray = "[\"/old/g1.jpg\",\"/old/g2.jpg\"]"
            });

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/new/single.png" }
                });
            uploadMock
                .Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO> { new() { Success = true, ImageUrl = "/new/g3.jpg" } }
                    }
                });

            var svc = new CATE_ProductCategoryService(baseRepo, uploadMock.Object);
            var updated = await svc.UpdateWithFileAsync(new CATE_ProductCategoryUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                newerMenuIcon = CreateFakeFormFile("menu.png"),
                newerAvatarIcon = null, // giữ nguyên
                newerBackground = CreateFakeFormFile("bg.png"),
                currentGalleryArray = new List<string> { "/old/g2.jpg" },
                newerGallery = new List<IFormFile> { CreateFakeFormFile("g3.jpg") }
            });

            Assert.NotNull(updated);
            Assert.Equal("/new/single.png", updated!.pathMenuIcon);
            Assert.Equal("/old/avatar.png", updated.pathAvatarIcon);
            Assert.Equal("/new/single.png", updated.pathBackground);
            Assert.Contains("/old/g2.jpg", updated.pathGalleryArray);
            Assert.Contains("/new/g3.jpg", updated.pathGalleryArray);
            Assert.DoesNotContain("/old/g1.jpg", updated.pathGalleryArray);
        }
    }
}

