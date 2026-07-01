using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class SYS_ConfigRepositoryTests
    {
        [Fact]
        public async Task GetConfigsByTableAndGroupAsync_ReturnsMatching_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.SYS_Configs.AddRange(
                new SYS_Config { ConfigTable = "CONF_WebsiteConfig", ConfigGroup = "Home", ConfigKey = "A", ConfigValue = "1", IsDeleted = false },
                new SYS_Config { ConfigTable = "CONF_WebsiteConfig", ConfigGroup = "Home", ConfigKey = "B", ConfigValue = "2", IsDeleted = true },
                new SYS_Config { ConfigTable = "CONF_WebsiteConfig", ConfigGroup = "Footer", ConfigKey = "C", ConfigValue = "3", IsDeleted = false },
                new SYS_Config { ConfigTable = "Other", ConfigGroup = "Home", ConfigKey = "D", ConfigValue = "4", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new SYS_ConfigRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetConfigsByTableAndGroupAsync("conf_websiteconfig", "home");

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("A", result[0].ConfigKey);
        }
    }
}

