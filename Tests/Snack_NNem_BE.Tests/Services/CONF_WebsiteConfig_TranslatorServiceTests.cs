using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.CONF_WebsiteConfig_Translators;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class CONF_WebsiteConfig_TranslatorServiceTests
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
        public async Task UpdateWithFileAsync_MergesCurrentGalleryArrayWithNewUploads()
        {
            using var fx = new SqliteDbFixture();

            var baseRepo = new BaseRepository<CONF_WebsiteConfig_Translator>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await baseRepo.CreateAsync(new CONF_WebsiteConfig_Translator
            {
                WebsiteConfigId = 1,
                LanguageId = 1,
                TranslateValue = "Seed",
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

            var svc = new CONF_WebsiteConfig_TranslatorService(baseRepo, uploadMock.Object);
            var updated = await svc.UpdateWithFileAsync(new CONF_WebsiteConfig_TranslatorUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                currentGalleryArray = new List<string> { "/old/2.jpg" },
                newerGallery = new List<IFormFile> { CreateFakeFormFile("3.jpg") }
            });

            Assert.NotNull(updated);
            Assert.Contains("/old/2.jpg", updated!.pathGalleryArray);
            Assert.Contains("/new/3.jpg", updated.pathGalleryArray);
            Assert.DoesNotContain("/old/1.jpg", updated.pathGalleryArray);
        }
    }
}

