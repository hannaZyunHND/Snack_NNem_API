using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.VOU_VoucherItems;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Repositories
{
    public class VOU_VoucherItemRepositoryTests
    {
        [Fact]
        public async Task ItemCodeExistsAsync_ReturnsTrue_WhenNotSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.VOU_VoucherItems.Add(new VOU_VoucherItem
            {
                VoucherGroupId = 1,
                ItemCode = "ABC12345",
                IsDeleted = false
            });
            await fx.DbContext.SaveChangesAsync();

            var repo = new VOU_VoucherItemRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            Assert.True(await repo.ItemCodeExistsAsync("ABC12345"));
            Assert.False(await repo.ItemCodeExistsAsync("ZZZZZZZZ"));
        }

        [Fact]
        public async Task ItemCodeExistsAsync_IgnoresSoftDeleted()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.VOU_VoucherItems.Add(new VOU_VoucherItem
            {
                VoucherGroupId = 1,
                ItemCode = "REUSED1",
                IsDeleted = true
            });
            await fx.DbContext.SaveChangesAsync();

            var repo = new VOU_VoucherItemRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            Assert.False(await repo.ItemCodeExistsAsync("REUSED1"));
        }

        [Fact]
        public async Task GetByVoucherGroupIdAsync_ReturnsOnlyMatchingNonDeleted_OrderedById()
        {
            using var fx = new SqliteDbFixture();

            fx.DbContext.VOU_VoucherItems.AddRange(
                new VOU_VoucherItem { VoucherGroupId = 10, ItemCode = "A1", IsDeleted = false },
                new VOU_VoucherItem { VoucherGroupId = 10, ItemCode = "B2", IsDeleted = false },
                new VOU_VoucherItem { VoucherGroupId = 99, ItemCode = "X9", IsDeleted = false },
                new VOU_VoucherItem { VoucherGroupId = 10, ItemCode = "DEL", IsDeleted = true });
            await fx.DbContext.SaveChangesAsync();

            var repo = new VOU_VoucherItemRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var list = await repo.GetByVoucherGroupIdAsync(10);

            Assert.Equal(2, list.Count);
            Assert.Equal(new[] { "A1", "B2" }, list.OrderBy(x => x.Id).Select(x => x.ItemCode));
        }
    }
}
