using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.MENU_HeaderMenus;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.MENU_HeaderMenus;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class MENU_HeaderMenuServiceTests
    {
        private static IFormFile BuildFakeFile(string fileName = "icon.png", string contentType = "image/png")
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
        public async Task CreateWithFileAsync_UploadsAndSavesPathIcon()
        {
            using var fx = new SqliteDbFixture();

            var repo = new MENU_HeaderMenuRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    StatusCode = 200,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/uploads/icon.png" }
                });

            var service = new MENU_HeaderMenuService(repo, uploadMock.Object);

            var created = await service.CreateWithFileAsync(new MENU_HeaderMenuCreateWithFileRequestDTO
            {
                Name = "Home",
                Url = "/",
                ParentId = null,
                iconFile = BuildFakeFile()
            }, CancellationToken.None);

            Assert.NotNull(created);
            Assert.Equal("/uploads/icon.png", created.pathIcon);
            Assert.Equal(1, fx.DbContext.MENU_HeaderMenus.Count());
        }

        [Fact]
        public async Task UpdateWithFileAsync_WhenNoNewFile_KeepsCurrentIconPath()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.MENU_HeaderMenus.Add(new MENU_HeaderMenu
            {
                Name = "Home",
                Url = "/",
                ParentId = null,
                pathIcon = "/uploads/old.png",
                IsDeleted = false
            });
            await fx.DbContext.SaveChangesAsync();

            var repo = new MENU_HeaderMenuRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var uploadMock = new Mock<IUploadService>();
            var service = new MENU_HeaderMenuService(repo, uploadMock.Object);

            var menu = fx.DbContext.MENU_HeaderMenus.First();
            var updated = await service.UpdateWithFileAsync(new MENU_HeaderMenuUpdateWithFileRequestDTO
            {
                Id = menu.Id,
                Name = "Home2",
                Url = "/home",
                ParentId = 1,
                currentIconPath = "/uploads/old.png",
                newerIconFile = null
            }, CancellationToken.None);

            Assert.NotNull(updated);
            Assert.Equal("/uploads/old.png", updated!.pathIcon);
            uploadMock.Verify(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}

