using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.FAB_FoodMenu_Translators;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class FAB_FoodMenu_TranslatorRepositoryTests
    {
        [Fact]
        public async Task GetByFoodMenuIdAsync_ExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.FAB_FoodMenu_Translators.AddRange(
                new FAB_FoodMenu_Translator { FoodMenuId = 1, LanguageId = 1, HeadingTitle = "A", IsDeleted = false },
                new FAB_FoodMenu_Translator { FoodMenuId = 1, LanguageId = 2, HeadingTitle = "B", IsDeleted = true },
                new FAB_FoodMenu_Translator { FoodMenuId = 2, LanguageId = 1, HeadingTitle = "C", IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new FAB_FoodMenu_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var list = await repo.GetByFoodMenuIdAsync(1);
            Assert.Single(list);
            Assert.Equal("A", list[0].HeadingTitle);
        }

        [Fact]
        public async Task CreateOrGetByFoodMenuIdAndLanguageAsync_CreatesOnce()
        {
            using var fx = new SqliteDbFixture();

            var repo = new FAB_FoodMenu_TranslatorRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var a = await repo.CreateOrGetByFoodMenuIdAndLanguageAsync(10, 2);
            var b = await repo.CreateOrGetByFoodMenuIdAndLanguageAsync(10, 2);
            Assert.Equal(a.Id, b.Id);
            Assert.Equal(1, fx.DbContext.FAB_FoodMenu_Translators.Count(x => x.FoodMenuId == 10 && x.LanguageId == 2));
        }
    }
}
