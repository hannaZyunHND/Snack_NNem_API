using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.SYS_Languages;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class SYS_LanguageRepositoryTests
    {
        [Fact]
        public async Task GetMainLanguageAsync_ReturnsMain_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.SYS_Languages.AddRange(
                new SYS_Language { Name = "VN", TwoDigitCode = "vi", IsMainLanguage = false, IsDeleted = false },
                new SYS_Language { Name = "EN", TwoDigitCode = "en", IsMainLanguage = true, IsDeleted = true },
                new SYS_Language { Name = "JP", TwoDigitCode = "ja", IsMainLanguage = true, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new SYS_LanguageRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var main = await repo.GetMainLanguageAsync();

            Assert.NotNull(main);
            Assert.Equal("JP", main!.Name);
        }

        [Fact]
        public async Task SetMainLanguageAsync_SetsTargetTrue_AndUnsetsOthers()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.SYS_Languages.AddRange(
                new SYS_Language { Name = "VN", TwoDigitCode = "vi", IsMainLanguage = true, IsDeleted = false },
                new SYS_Language { Name = "EN", TwoDigitCode = "en", IsMainLanguage = false, IsDeleted = false },
                new SYS_Language { Name = "JP", TwoDigitCode = "ja", IsMainLanguage = true, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new SYS_LanguageRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var en = fx.DbContext.SYS_Languages.First(x => x.TwoDigitCode == "en");
            var updated = await repo.SetMainLanguageAsync(en.Id);

            Assert.NotNull(updated);
            Assert.True(updated!.IsMainLanguage);

            var all = fx.DbContext.SYS_Languages.ToList();
            Assert.Single(all.Where(x => x.IsMainLanguage == true));
            Assert.Equal(en.Id, all.Single(x => x.IsMainLanguage == true).Id);
        }

        [Fact]
        public async Task CreateOrGetLanguageAsync_CreatesIfNotFound_AndReturnsExistingIfFound()
        {
            using var fx = new SqliteDbFixture();

            var repo = new SYS_LanguageRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var created = await repo.CreateOrGetLanguageAsync("vi", "vi-VN", "Tiếng Việt");
            Assert.NotNull(created);
            Assert.Equal("vi", created.TwoDigitCode);

            var created2 = await repo.CreateOrGetLanguageAsync("vi", "vi-VN", "Tiếng Việt");
            Assert.Equal(created.Id, created2.Id);

            Assert.Equal(1, fx.DbContext.SYS_Languages.Count(x => x.TwoDigitCode == "vi"));
        }
    }
}

