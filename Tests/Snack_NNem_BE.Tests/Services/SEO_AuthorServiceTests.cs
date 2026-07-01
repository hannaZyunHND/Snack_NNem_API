using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.SEO_Authors;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class SEO_AuthorServiceTests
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
        public async Task CreateWithFileAsync_UploadsAvatarAndStoresPath()
        {
            using var fx = new SqliteDbFixture();
            var baseRepo = new BaseRepository<SEO_Author>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var uploadMock = new Mock<IUploadService>();
            uploadMock.Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/author/a.png" }
                });

            var svc = new SEO_AuthorService(baseRepo, uploadMock.Object);
            var created = await svc.CreateWithFileAsync(new SEO_AuthorCreateWithFileRequestDTO
            {
                Name = "A",
                avatarFile = CreateFakeFormFile("a.png")
            });

            Assert.NotNull(created);
            Assert.Equal("/author/a.png", created.pathAvatar);
        }

        [Fact]
        public async Task UpdateWithFileAsync_KeepOrReplaceAvatarByNewerAvatar()
        {
            using var fx = new SqliteDbFixture();
            var baseRepo = new BaseRepository<SEO_Author>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await baseRepo.CreateAsync(new SEO_Author { Name = "Old", pathAvatar = "/author/old.png" });

            var uploadMock = new Mock<IUploadService>();
            uploadMock.Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/author/new.png" }
                });

            var svc = new SEO_AuthorService(baseRepo, uploadMock.Object);

            var noNewFile = await svc.UpdateWithFileAsync(new SEO_AuthorUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                Name = "NoChangeAvatar"
            });
            Assert.Equal("/author/old.png", noNewFile!.pathAvatar);

            var hasNewFile = await svc.UpdateWithFileAsync(new SEO_AuthorUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                newerAvatar = CreateFakeFormFile("new.png")
            });
            Assert.Equal("/author/new.png", hasNewFile!.pathAvatar);
        }
    }
}

