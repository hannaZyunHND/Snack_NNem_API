using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.PRO_ComboInProduct_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class PRO_ComboInProduct_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByComboIdAsync_ReturnsItems_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.PRO_ComboInProduct_Translators.AddRange(
                new PRO_ComboInProduct_Translator { ComboId = 1, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new PRO_ComboInProduct_Translator { ComboId = 1, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new PRO_ComboInProduct_Translator { ComboId = 2, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new PRO_ComboInProduct_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var list = await repo.GetByComboIdAsync(1);
            Assert.Single(list);
            Assert.Equal("A", list[0].HeadingTitle);
        }

        [Fact]
        public async Task CreateOrGetByComboIdAndLanguageAsync_CreatesIfNotFound_AndReturnsExistingIfFound()
        {
            using var fx = new SqliteDbFixture();

            var repo = new PRO_ComboInProduct_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var created = await repo.CreateOrGetByComboIdAndLanguageAsync(10, 2);
            Assert.NotNull(created);
            Assert.Equal(10, created.ComboId);
            Assert.Equal(2, created.LanguageId);

            var existed = await repo.CreateOrGetByComboIdAndLanguageAsync(10, 2);
            Assert.Equal(created.Id, existed.Id);
            Assert.Equal(1, fx.DbContext.PRO_ComboInProduct_Translators.Count(x => x.ComboId == 10 && x.LanguageId == 2));
        }
    }
}

