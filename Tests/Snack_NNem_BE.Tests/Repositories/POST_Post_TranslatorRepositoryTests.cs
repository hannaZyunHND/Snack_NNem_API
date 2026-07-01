using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.POST_Post_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class POST_Post_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByPostIdAsync_ReturnsMatching_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.POST_Post_Translators.AddRange(
                new POST_Post_Translator { ProductId = 30, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new POST_Post_Translator { ProductId = 30, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new POST_Post_Translator { ProductId = 31, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new POST_Post_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetByPostIdAsync(30);
            Assert.Single(result);
            Assert.Equal("A", result[0].HeadingTitle);
        }

        [Fact]
        public async Task GetByPostIdAndLanguageIdAsync_ReturnsMatchedTranslatorOrNull()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.POST_Post_Translators.Add(
                new POST_Post_Translator { ProductId = 40, LanguageId = 1, HeadingTitle = "VN", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new POST_Post_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.GetByPostIdAndLanguageIdAsync(40, 1);
            Assert.NotNull(existed);
            Assert.Equal("VN", existed!.HeadingTitle);

            var notFound = await repo.GetByPostIdAndLanguageIdAsync(40, 2);
            Assert.Null(notFound);
        }

        [Fact]
        public async Task CreateOrGetByPostIdAndLanguageAsync_ReturnsExistingOrCreatesPersistedObject()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.POST_Post_Translators.Add(
                new POST_Post_Translator { ProductId = 50, LanguageId = 2, HeadingTitle = "Existed", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new POST_Post_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.CreateOrGetByPostIdAndLanguageAsync(50, 2);
            Assert.Equal("Existed", existed.HeadingTitle);

            var created = await repo.CreateOrGetByPostIdAndLanguageAsync(50, 3);
            Assert.True(created.Id > 0);
            Assert.Equal(50, created.ProductId);
            Assert.Equal(3, created.LanguageId);
        }
    }
}

