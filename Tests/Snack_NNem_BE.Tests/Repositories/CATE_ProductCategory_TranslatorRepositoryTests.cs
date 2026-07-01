using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.CATE_ProductCategory_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class CATE_ProductCategory_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByProductCategoryIdAsync_ReturnsMatching_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.CATE_ProductCategory_Translators.AddRange(
                new CATE_ProductCategory_Translator { ProductCategoryId = 10, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new CATE_ProductCategory_Translator { ProductCategoryId = 10, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new CATE_ProductCategory_Translator { ProductCategoryId = 11, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CATE_ProductCategory_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetByProductCategoryIdAsync(10);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("A", result[0].HeadingTitle);
        }

        [Fact]
        public async Task CreateOrGetByProductCategoryIdAndLanguageAsync_ReturnsExistingOrCreatesPersistedObject()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.CATE_ProductCategory_Translators.Add(
                new CATE_ProductCategory_Translator { ProductCategoryId = 7, LanguageId = 1, HeadingTitle = "Existed", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CATE_ProductCategory_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.CreateOrGetByProductCategoryIdAndLanguageAsync(7, 1);
            Assert.Equal("Existed", existed.HeadingTitle);

            var createdNew = await repo.CreateOrGetByProductCategoryIdAndLanguageAsync(7, 2);
            Assert.Equal(7, createdNew.ProductCategoryId);
            Assert.Equal(2, createdNew.LanguageId);
            Assert.True(createdNew.Id > 0);
            Assert.Equal(2, fx.DbContext.CATE_ProductCategory_Translators.Count(x => x.ProductCategoryId == 7));
        }
    }
}

