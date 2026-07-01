using Microsoft.AspNetCore.Http;
using Moq;
using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.FAB_FoodMenus;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.FAB_FoodMenus;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class FAB_FoodMenuServiceTests
    {
        private static IFormFile CreateFakeFormFile(string fileName)
        {
            var bytes = new byte[] { 1, 2, 3 };
            var ms = new MemoryStream(bytes);
            return new FormFile(ms, 0, ms.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };
        }

        [Fact]
        public async Task CreateWithFileAsync_SerializesGalleryPaths()
        {
            using var fx = new SqliteDbFixture();

            var repo = new FAB_FoodMenuRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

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
                            new() { Success = true, ImageUrl = "/fab/1.jpg" },
                            new() { Success = true, ImageUrl = "/fab/2.jpg" }
                        }
                    }
                });

            var svc = new FAB_FoodMenuService(repo, uploadMock.Object);

            var created = await svc.CreateWithFileAsync(new FAB_FoodMenuCreateWithFileRequestDTO
            {
                Name = "Menu 1",
                Url = "/thuc-don",
                IsShowHomePage = true,
                galleryFiles = new List<IFormFile> { CreateFakeFormFile("1.jpg"), CreateFakeFormFile("2.jpg") }
            });

            Assert.NotNull(created);
            var arr = JsonConvert.DeserializeObject<List<string>>(created.pathGalleryArray ?? "[]");
            Assert.NotNull(arr);
            Assert.Equal(2, arr!.Count);
            Assert.Contains("/fab/1.jpg", arr);
        }

        [Fact]
        public async Task UpdateWithFileAsync_MergesCurrentAndNewerGallery()
        {
            using var fx = new SqliteDbFixture();

            var repo = new FAB_FoodMenuRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await repo.CreateAsync(new FAB_FoodMenu
            {
                Name = "M",
                pathGalleryArray = JsonConvert.SerializeObject(new List<string> { "/keep.jpg" })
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
                            new() { Success = true, ImageUrl = "/new.jpg" }
                        }
                    }
                });

            var svc = new FAB_FoodMenuService(repo, uploadMock.Object);

            var updated = await svc.UpdateWithFileAsync(new FAB_FoodMenuUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                Name = "M2",
                currentGalleryArray = new List<string> { "/keep.jpg" },
                newerGallery = new List<IFormFile> { CreateFakeFormFile("n.png") }
            });

            Assert.NotNull(updated);
            var arr = JsonConvert.DeserializeObject<List<string>>(updated!.pathGalleryArray ?? "[]") ?? new List<string>();
            Assert.Contains("/keep.jpg", arr);
            Assert.Contains("/new.jpg", arr);
        }
    }
}
