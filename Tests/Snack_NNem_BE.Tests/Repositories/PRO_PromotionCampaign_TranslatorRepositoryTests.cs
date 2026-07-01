using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.PRO_PromotionCampaign_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class PRO_PromotionCampaign_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByPromotionCampaignIdAsync_ExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.PRO_PromotionCampaign_Translators.AddRange(
                new PRO_PromotionCampaign_Translator { PromotionCampaignId = 1, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new PRO_PromotionCampaign_Translator { PromotionCampaignId = 1, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new PRO_PromotionCampaign_Translator { PromotionCampaignId = 2, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new PRO_PromotionCampaign_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var list = await repo.GetByPromotionCampaignIdAsync(1);
            Assert.Single(list);
            Assert.Equal("A", list[0].HeadingTitle);
        }

        [Fact]
        public async Task CreateOrGetByPromotionCampaignIdAndLanguageAsync_CreatesOnce()
        {
            using var fx = new SqliteDbFixture();

            var repo = new PRO_PromotionCampaign_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var a = await repo.CreateOrGetByPromotionCampaignIdAndLanguageAsync(10, 2);
            var b = await repo.CreateOrGetByPromotionCampaignIdAndLanguageAsync(10, 2);
            Assert.Equal(a.Id, b.Id);
        }
    }
}
