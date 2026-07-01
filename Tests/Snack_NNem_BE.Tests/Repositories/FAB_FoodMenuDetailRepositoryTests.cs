using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.FAB_FoodMenuDetails;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class FAB_FoodMenuDetailRepositoryTests
    {
        [Fact]
        public async Task GetMenuDetailByFoodMenuIdAsync_OrdersByDisplayOrder_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.FAB_FoodMenuDetails.AddRange(
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 10, DisplayOrder = 2, IsActive = true, IsDeleted = false },
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 11, DisplayOrder = 1, IsActive = true, IsDeleted = false },
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 12, DisplayOrder = null, IsActive = true, IsDeleted = false },
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 99, DisplayOrder = 0, IsActive = true, IsDeleted = true },
                new FAB_FoodMenuDetail { FoodMenuId = 2, ProductId = 20, DisplayOrder = 1, IsActive = true, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new FAB_FoodMenuDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var list = await repo.GetMenuDetailByFoodMenuIdAsync(1);

            Assert.Equal(3, list.Count);
            Assert.Equal(11, list[0].ProductId);
            Assert.Equal(10, list[1].ProductId);
            Assert.Equal(12, list[2].ProductId);
        }
    }
}
