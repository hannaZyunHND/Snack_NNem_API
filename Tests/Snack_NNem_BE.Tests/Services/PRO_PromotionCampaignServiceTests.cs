using Microsoft.AspNetCore.Http;
using Moq;
using Newtonsoft.Json;
using Snack_NNem_BE.DTOs.CMS.PRO_PromotionCampaigns;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Enums;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.PRO_PromotionCampaigns;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class PRO_PromotionCampaignServiceTests
    {
        private static IFormFile FakeFile(string name = "x.png")
        {
            var b = new byte[] { 1 };
            var ms = new MemoryStream(b);
            return new FormFile(ms, 0, b.Length, "f", name)
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };
        }

        [Fact]
        public async Task CreateWithFileAsync_StoresBannerGalleryAndDisplayPosition()
        {
            using var fx = new SqliteDbFixture();

            var repo = new PRO_PromotionCampaignRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var upload = new Mock<IUploadService>();
            upload.Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/b/banner.jpg" }
                });
            upload.Setup(x => x.UploadMultipleAsync(It.IsAny<IEnumerable<IFormFile>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadMultipleResponseDTO>
                {
                    Success = true,
                    Data = new UploadMultipleResponseDTO
                    {
                        Items = new List<UploadSingleResponseDTO>
                        {
                            new() { Success = true, ImageUrl = "/g/1.jpg" }
                        }
                    }
                });

            var svc = new PRO_PromotionCampaignService(repo, upload.Object);

            var created = await svc.CreateWithFileAsync(new PRO_PromotionCampaignCreateWithFileRequestDTO
            {
                Name = "Tet",
                DisplayPosition = PRO_PromotionCampaignDisplayPosition.POPUP,
                bannerFile = FakeFile(),
                galleryFiles = new List<IFormFile> { FakeFile("1.jpg") }
            });

            Assert.Equal("/b/banner.jpg", created.pathBanner);
            Assert.Equal(PRO_PromotionCampaignDisplayPosition.POPUP, created.DisplayPosition);
            var arr = JsonConvert.DeserializeObject<List<string>>(created.pathGalleryArray ?? "[]");
            Assert.Contains("/g/1.jpg", arr!);
        }

        [Fact]
        public async Task UpdateWithFileAsync_KeepsBannerWhenNoNewer_PreservesGalleryWhenCurrentNull()
        {
            using var fx = new SqliteDbFixture();

            var repo = new PRO_PromotionCampaignRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await repo.CreateAsync(new PRO_PromotionCampaign
            {
                Name = "X",
                pathBanner = "/old/b.png",
                pathGalleryArray = JsonConvert.SerializeObject(new List<string> { "/g/a.jpg" }),
                DisplayPosition = PRO_PromotionCampaignDisplayPosition.HEADER
            });

            var upload = new Mock<IUploadService>();
            var svc = new PRO_PromotionCampaignService(repo, upload.Object);

            var updated = await svc.UpdateWithFileAsync(new PRO_PromotionCampaignUpdateWithFileRequestDTO
            {
                Id = seed.Id,
                newerBanner = null,
                currentGalleryArray = null,
                newerGallery = null
            });

            Assert.NotNull(updated);
            Assert.Equal("/old/b.png", updated!.pathBanner);
            var arr = JsonConvert.DeserializeObject<List<string>>(updated.pathGalleryArray ?? "[]");
            Assert.Contains("/g/a.jpg", arr!);
        }
    }
}
