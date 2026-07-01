using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfigs;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class CONF_WebsiteConfigServiceTests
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
        public async Task CreateWithFileAsync_UploadsAndStoresPathGalleryArrayJson()
        {
            using var fx = new SqliteDbFixture();

            var baseRepo = new BaseRepository<CONF_WebsiteConfig>(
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
                    StatusCode = StatusCodes.Status200OK,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO>
                        {
                            new() { Success = true, ImageUrl = "/2026/03/24/a.jpg" },
                            new() { Success = true, ImageUrl = "/2026/03/24/b.png" }
                        }
                    }
                });

            var svc = new CONF_WebsiteConfigService(baseRepo, uploadMock.Object);

            var created = await svc.CreateWithFileAsync(new CONF_WebsiteConfigCreateWithFileRequestDTO
            {
                cfPage = "Home",
                cfConfigType = "Banner",
                ConfigKey = "k",
                ConfigValue = "v",
                galleryFiles = new List<IFormFile> { CreateFakeFormFile("a.jpg"), CreateFakeFormFile("b.png") }
            });

            Assert.NotNull(created);
            Assert.True(created.Id > 0);
            Assert.Contains("/2026/03/24/a.jpg", created.pathGalleryArray);
            Assert.Contains("/2026/03/24/b.png", created.pathGalleryArray);
        }

        [Fact]
        public async Task UpdateWithFileAsync_MergesCurrentGalleryArrayWithNewUploads()
        {
            using var fx = new SqliteDbFixture();

            var baseRepo = new BaseRepository<CONF_WebsiteConfig>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var seed = await baseRepo.CreateAsync(new CONF_WebsiteConfig
            {
                cfPage = "Home",
                ConfigKey = "k",
                pathGalleryArray = "[\"/old/1.jpg\",\"/old/2.jpg\"]"
            });

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Data = new UploadMultipleResponseDTO
                    {
                        Success = true,
                        Items = new List<UploadSingleResponseDTO>
                        {
                            new() { Success = true, ImageUrl = "/new/3.jpg" }
                        }
                    }
                });

            var svc = new CONF_WebsiteConfigService(baseRepo, uploadMock.Object);

            var updated = await svc.UpdateWithFileAsync(new CONF_WebsiteConfigUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                currentGalleryArray = new List<string> { "/old/2.jpg" }, // user giữ lại 1 ảnh
                newerGallery = new List<IFormFile> { CreateFakeFormFile("3.jpg") }
            });

            Assert.NotNull(updated);
            Assert.Contains("/old/2.jpg", updated.pathGalleryArray);
            Assert.Contains("/new/3.jpg", updated.pathGalleryArray);
            Assert.DoesNotContain("/old/1.jpg", updated.pathGalleryArray);
        }
    }
}

