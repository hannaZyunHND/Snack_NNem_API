using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.SYS_Languages;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class SYS_LanguageServiceTests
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
        public async Task CreateWithFileAsync_UploadsFlag_AndStoresPathFlag()
        {
            using var fx = new SqliteDbFixture();
            var baseRepo = new BaseRepository<SYS_Language>(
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
                    StatusCode = StatusCodes.Status200OK,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/flags/vi.png" }
                });

            var svc = new SYS_LanguageService(baseRepo, uploadMock.Object);
            var created = await svc.CreateWithFileAsync(new SYS_LanguageCreateWithFileRequestDTO
            {
                Name = "Vietnamese",
                TwoDigitCode = "vi",
                flagFile = CreateFakeFormFile("vi.png")
            });

            Assert.NotNull(created);
            Assert.Equal("/flags/vi.png", created.pathFlag);
        }

        [Fact]
        public async Task UpdateWithFileAsync_WhenNoNewerFlag_KeepsOldPathFlag()
        {
            using var fx = new SqliteDbFixture();
            var baseRepo = new BaseRepository<SYS_Language>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await baseRepo.CreateAsync(new SYS_Language
            {
                Name = "English",
                TwoDigitCode = "en",
                pathFlag = "/flags/en-old.png"
            });

            var uploadMock = new Mock<IUploadService>();
            var svc = new SYS_LanguageService(baseRepo, uploadMock.Object);

            var updated = await svc.UpdateWithFileAsync(new SYS_LanguageUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                Name = "English (US)",
                newerFlag = null
            });

            Assert.NotNull(updated);
            Assert.Equal("/flags/en-old.png", updated!.pathFlag);
            Assert.Equal("English (US)", updated.Name);
        }

        [Fact]
        public async Task UpdateWithFileAsync_WhenHasNewerFlag_ReplacesPathFlag()
        {
            using var fx = new SqliteDbFixture();
            var baseRepo = new BaseRepository<SYS_Language>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await baseRepo.CreateAsync(new SYS_Language
            {
                Name = "Japanese",
                TwoDigitCode = "ja",
                pathFlag = "/flags/ja-old.png"
            });

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    StatusCode = StatusCodes.Status200OK,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/flags/ja-new.png" }
                });

            var svc = new SYS_LanguageService(baseRepo, uploadMock.Object);
            var updated = await svc.UpdateWithFileAsync(new SYS_LanguageUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                newerFlag = CreateFakeFormFile("ja.png")
            });

            Assert.NotNull(updated);
            Assert.Equal("/flags/ja-new.png", updated!.pathFlag);
        }
    }
}

