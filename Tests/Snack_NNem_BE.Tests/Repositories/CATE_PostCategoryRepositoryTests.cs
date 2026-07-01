using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.CATE_PostCategories;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class CATE_PostCategoryRepositoryTests
    {
        [Fact]
        public async Task GetFlatTreeAsync_ReturnsIdParentIdLabel_AndExcludesSoftDeleted()
        {
            using var fx = new SqliteDbFixture();
            fx.DbContext.CATE_PostCategories.AddRange(
                new CATE_PostCategory { Name = "News", ParentId = null, IsDeleted = false },
                new CATE_PostCategory { Name = "Blog", IsDeleted = true },
                new CATE_PostCategory { Name = "Event", ParentId = 1, IsDeleted = false }
            );
            await fx.DbContext.SaveChangesAsync();

            var repo = new CATE_PostCategoryRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock()
            );

            var result = await repo.GetFlatTreeAsync();
            Assert.Equal(2, result.Count);
            Assert.All(result, x => Assert.False(string.IsNullOrWhiteSpace(x.Label)));
            Assert.Contains(result, x => x.Label == "Event" && x.ParentId == 1);
        }
    }
}

