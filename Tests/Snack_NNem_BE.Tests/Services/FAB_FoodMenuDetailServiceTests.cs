using Snack_NNem_BE.DTOs.CMS.FAB_FoodMenuDetails;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.FAB_FoodMenuDetails;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class FAB_FoodMenuDetailServiceTests
    {
        [Fact]
        public async Task MergeMenuAsync_DeletesNotInRequest_UpdatesExisting_CreatesNew()
        {
            using var fx = new SqliteDbFixture();

            var repo = new FAB_FoodMenuDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            fx.DbContext.FAB_FoodMenuDetails.AddRange(
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 10, DisplayOrder = 1, IsActive = true, IsDeleted = false },
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 20, DisplayOrder = 2, IsActive = true, IsDeleted = false },
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 30, DisplayOrder = 3, IsActive = true, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var rows = fx.DbContext.FAB_FoodMenuDetails.Where(x => x.FoodMenuId == 1).OrderBy(x => x.Id).ToList();
            var idKeep = rows[0].Id;
            var idRemove1 = rows[1].Id;
            var idRemove2 = rows[2].Id;

            var svc = new FAB_FoodMenuDetailService(repo);

            var result = await svc.MergeMenuAsync(1, new List<FAB_FoodMenuDetailMergeItemDTO>
            {
                new() { Id = idKeep, ProductId = 10, DisplayOrder = 99, IsActive = false },
                new() { ProductId = 40, DisplayOrder = 2, IsActive = true }
            });

            Assert.Equal(2, result.Count);
            Assert.Contains(result, x => x.Id == idKeep && x.DisplayOrder == 99 && x.IsActive == false);
            Assert.Contains(result, x => x.ProductId == 40);

            Assert.True(fx.DbContext.FAB_FoodMenuDetails.Single(x => x.Id == idRemove1).IsDeleted);
            Assert.True(fx.DbContext.FAB_FoodMenuDetails.Single(x => x.Id == idRemove2).IsDeleted);
        }

        [Fact]
        public async Task MergeMenuAsync_EmptyRequest_SoftDeletesAllForMenu()
        {
            using var fx = new SqliteDbFixture();

            var repo = new FAB_FoodMenuDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            fx.DbContext.FAB_FoodMenuDetails.Add(new FAB_FoodMenuDetail
            {
                FoodMenuId = 5,
                ProductId = 1,
                DisplayOrder = 1,
                IsDeleted = false
            });
            await fx.DbContext.SaveChangesAsync();

            var svc = new FAB_FoodMenuDetailService(repo);
            var result = await svc.MergeMenuAsync(5, new List<FAB_FoodMenuDetailMergeItemDTO>());

            Assert.Empty(result);
            Assert.True(fx.DbContext.FAB_FoodMenuDetails.Single().IsDeleted);
        }

        [Fact]
        public async Task MergeMenuAsync_DoesNotTouchOtherMenus()
        {
            using var fx = new SqliteDbFixture();

            var repo = new FAB_FoodMenuDetailRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            fx.DbContext.FAB_FoodMenuDetails.AddRange(
                new FAB_FoodMenuDetail { FoodMenuId = 1, ProductId = 1, IsDeleted = false },
                new FAB_FoodMenuDetail { FoodMenuId = 2, ProductId = 2, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var svc = new FAB_FoodMenuDetailService(repo);
            await svc.MergeMenuAsync(1, new List<FAB_FoodMenuDetailMergeItemDTO>());

            Assert.True(fx.DbContext.FAB_FoodMenuDetails.Single(x => x.FoodMenuId == 1).IsDeleted);
            Assert.False(fx.DbContext.FAB_FoodMenuDetails.Single(x => x.FoodMenuId == 2).IsDeleted);
        }
    }
}
