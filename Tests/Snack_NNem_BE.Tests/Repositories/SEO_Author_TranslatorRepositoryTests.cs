using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.SEO_Author_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class SEO_Author_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByAuthorIdAsync_ReturnsMatching_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.SEO_Author_Translators.AddRange(
                new SEO_Author_Translator { AuthorId = 1, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new SEO_Author_Translator { AuthorId = 1, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new SEO_Author_Translator { AuthorId = 2, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new SEO_Author_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetByAuthorIdAsync(1);
            Assert.Single(result);
            Assert.Equal("A", result[0].HeadingTitle);
        }

        [Fact]
        public async Task CreateOrGetByAuthorIdAndLanguageAsync_ReturnsExistingOrCreatesPersistedObject()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.SEO_Author_Translators.Add(
                new SEO_Author_Translator { AuthorId = 5, LanguageId = 2, HeadingTitle = "Existed", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new SEO_Author_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.CreateOrGetByAuthorIdAndLanguageAsync(5, 2);
            Assert.Equal("Existed", existed.HeadingTitle);

            var created = await repo.CreateOrGetByAuthorIdAndLanguageAsync(5, 3);
            Assert.True(created.Id > 0);
            Assert.Equal(5, created.AuthorId);
            Assert.Equal(3, created.LanguageId);
        }
    }
}

