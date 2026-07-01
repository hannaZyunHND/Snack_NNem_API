using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.CONF_WebsiteConfig_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class CONF_WebsiteConfig_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByWebsiteConfigIdAsync_ReturnsMatching_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.CONF_WebsiteConfig_Translators.AddRange(
                new CONF_WebsiteConfig_Translator { WebsiteConfigId = 1, LanguageId = 1, TranslateValue = "A", IsDeleted = false },
                new CONF_WebsiteConfig_Translator { WebsiteConfigId = 1, LanguageId = 2, TranslateValue = "B", IsDeleted = true },
                new CONF_WebsiteConfig_Translator { WebsiteConfigId = 2, LanguageId = 1, TranslateValue = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CONF_WebsiteConfig_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetByWebsiteConfigIdAsync(1);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("A", result[0].TranslateValue);
        }

        [Fact]
        public async Task CreateOrGetByWebsiteConfigIdAndLanguageAsync_ReturnsExistingOrCreatesPersistedObject()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.CONF_WebsiteConfig_Translators.Add(
                new CONF_WebsiteConfig_Translator { WebsiteConfigId = 5, LanguageId = 2, TranslateValue = "Existed", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CONF_WebsiteConfig_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.CreateOrGetByWebsiteConfigIdAndLanguageAsync(5, 2);
            Assert.Equal("Existed", existed.TranslateValue);

            var createdNew = await repo.CreateOrGetByWebsiteConfigIdAndLanguageAsync(5, 3);
            Assert.Equal(5, createdNew.WebsiteConfigId);
            Assert.Equal(3, createdNew.LanguageId);
            Assert.True(createdNew.Id > 0);
            Assert.Equal(2, fx.DbContext.CONF_WebsiteConfig_Translators.Count(x => x.WebsiteConfigId == 5));
        }
    }
}

