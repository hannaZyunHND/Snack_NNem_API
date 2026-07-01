using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.CATE_PostCategory_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class CATE_PostCategory_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByPostCategoryIdAsync_ReturnsMatching_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.CATE_PostCategory_Translators.AddRange(
                new CATE_PostCategory_Translator { PostCategoryId = 20, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new CATE_PostCategory_Translator { PostCategoryId = 20, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new CATE_PostCategory_Translator { PostCategoryId = 21, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CATE_PostCategory_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetByPostCategoryIdAsync(20);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("A", result[0].HeadingTitle);
        }

        [Fact]
        public async Task CreateOrGetByPostCategoryIdAndLanguageAsync_ReturnsExistingOrCreatesPersistedObject()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.CATE_PostCategory_Translators.Add(
                new CATE_PostCategory_Translator { PostCategoryId = 9, LanguageId = 1, HeadingTitle = "Existed", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CATE_PostCategory_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.CreateOrGetByPostCategoryIdAndLanguageAsync(9, 1);
            Assert.Equal("Existed", existed.HeadingTitle);

            var createdNew = await repo.CreateOrGetByPostCategoryIdAndLanguageAsync(9, 3);
            Assert.Equal(9, createdNew.PostCategoryId);
            Assert.Equal(3, createdNew.LanguageId);
            Assert.True(createdNew.Id > 0);
            Assert.Equal(2, fx.DbContext.CATE_PostCategory_Translators.Count(x => x.PostCategoryId == 9));
        }
    }
}

