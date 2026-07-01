using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.PRO_Product_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class PRO_Product_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByProductIdAsync_ReturnsMatching_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.PRO_Product_Translators.AddRange(
                new PRO_Product_Translator { ProductId = 100, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new PRO_Product_Translator { ProductId = 100, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new PRO_Product_Translator { ProductId = 101, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new PRO_Product_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetByProductIdAsync(100);

            Assert.NotNull(result);
            Assert.Single(result);
            Assert.Equal("A", result[0].HeadingTitle);
        }

        [Fact]
        public async Task CreateOrGetByProductIdAndLanguageAsync_ReturnsExistingOrCreatesPersistedObject()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.PRO_Product_Translators.Add(
                new PRO_Product_Translator { ProductId = 12, LanguageId = 2, HeadingTitle = "Existed", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new PRO_Product_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.CreateOrGetByProductIdAndLanguageAsync(12, 2);
            Assert.Equal("Existed", existed.HeadingTitle);

            var createdNew = await repo.CreateOrGetByProductIdAndLanguageAsync(12, 5);
            Assert.Equal(12, createdNew.ProductId);
            Assert.Equal(5, createdNew.LanguageId);
            Assert.True(createdNew.Id > 0);
            Assert.Equal(2, fx.DbContext.PRO_Product_Translators.Count(x => x.ProductId == 12));
        }

        [Fact]
        public async Task GetByProductIdAndLanguageIdAsync_ReturnsMatchedTranslatorOrNull()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.PRO_Product_Translators.Add(
                new PRO_Product_Translator { ProductId = 20, LanguageId = 1, HeadingTitle = "VN", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new PRO_Product_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var existed = await repo.GetByProductIdAndLanguageIdAsync(20, 1);
            Assert.NotNull(existed);
            Assert.Equal("VN", existed!.HeadingTitle);

            var notFound = await repo.GetByProductIdAndLanguageIdAsync(20, 2);
            Assert.Null(notFound);
        }
    }
}

