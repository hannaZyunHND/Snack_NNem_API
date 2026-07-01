using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.CATE_ProductCategories;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class CATE_ProductCategoryRepositoryTests
    {
        [Fact]
        public async Task GetFlatTreeAsync_ReturnsIdParentIdLabel_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.CATE_ProductCategories.AddRange(
                new CATE_ProductCategory { Name = "Food", ParentId = null, IsDeleted = false },
                new CATE_ProductCategory { Name = "Drink", IsDeleted = true },
                new CATE_ProductCategory { Name = "Snack", ParentId = 1, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CATE_ProductCategoryRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetFlatTreeAsync();
            Assert.Equal(2, result.Count);
            Assert.All(result, x => Assert.False(string.IsNullOrWhiteSpace(x.Label)));
            Assert.Contains(result, x => x.Label == "Snack" && x.ParentId == 1);
        }
    }
}

