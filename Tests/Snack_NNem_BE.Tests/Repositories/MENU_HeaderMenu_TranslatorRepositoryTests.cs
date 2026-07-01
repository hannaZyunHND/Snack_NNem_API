using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.MENU_HeaderMenu_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class MENU_HeaderMenu_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByMenuIdAsync_ReturnsItems_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.MENU_HeaderMenu_Translators.AddRange(
                new MENU_HeaderMenu_Translator { MenuId = 1, LanguageId = 1, Title = "A", IsDeleted = false },
                new MENU_HeaderMenu_Translator { MenuId = 1, LanguageId = 2, Title = "B", IsDeleted = true },
                new MENU_HeaderMenu_Translator { MenuId = 2, LanguageId = 1, Title = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new MENU_HeaderMenu_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var list = await repo.GetByMenuIdAsync(1);
            Assert.Single(list);
            Assert.Equal("A", list[0].Title);
        }

        [Fact]
        public async Task CreateOrGetByMenuIdAndLanguageAsync_CreatesIfNotFound_AndReturnsExistingIfFound()
        {
            using var fx = new SqliteDbFixture();

            var repo = new MENU_HeaderMenu_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var created = await repo.CreateOrGetByMenuIdAndLanguageAsync(10, 2);
            Assert.NotNull(created);
            Assert.Equal(10, created.MenuId);
            Assert.Equal(2, created.LanguageId);

            var existed = await repo.CreateOrGetByMenuIdAndLanguageAsync(10, 2);
            Assert.Equal(created.Id, existed.Id);
            Assert.Equal(1, fx.DbContext.MENU_HeaderMenu_Translators.Count(x => x.MenuId == 10 && x.LanguageId == 2));
        }
    }
}

