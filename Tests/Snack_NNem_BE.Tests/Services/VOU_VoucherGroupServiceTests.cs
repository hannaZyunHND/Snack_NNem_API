using Snack_NNem_BE.DTOs.CMS.VOU_VoucherGroups;
using Snack_NNem_BE.Enums;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories.VOU_VoucherGroups;
using Snack_NNem_BE.Repositories.VOU_VoucherItems;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class VOU_VoucherGroupServiceTests
    {
        [Fact]
        public async Task CreateWithItemsAsync_QuantityOne_SetsIsAllowMultipleUsedTrue()
        {
            using var fx = new SqliteDbFixture();

            var groupRepo = new VOU_VoucherGroupRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());
            var itemRepo = new VOU_VoucherItemRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var svc = new VOU_VoucherGroupService(fx.DbContext, groupRepo, itemRepo);

            var result = await svc.CreateWithItemsAsync(new VOU_VoucherGroupCreateWithItemsRequestDTO
            {
                Name = "G1",
                QuantityItem = 1,
                DiscountType = VOU_VoucherGroupDiscountType.CASH,
                DiscountValue = 10m
            });

            Assert.Single(result.Items);
            Assert.True(result.Items[0].IsAllowMultipleUsed);
            var code = result.Items[0].ItemCode;
            Assert.NotNull(code);
            Assert.Equal(8, code.Length);
            Assert.True(code.All(c => char.IsAsciiLetterUpper(c) || (c >= '1' && c <= '9')));
        }

        [Fact]
        public async Task CreateWithItemsAsync_QuantityMany_SetsIsAllowMultipleUsedFalse_AllCodesUnique()
        {
            using var fx = new SqliteDbFixture();

            var groupRepo = new VOU_VoucherGroupRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());
            var itemRepo = new VOU_VoucherItemRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var svc = new VOU_VoucherGroupService(fx.DbContext, groupRepo, itemRepo);

            var result = await svc.CreateWithItemsAsync(new VOU_VoucherGroupCreateWithItemsRequestDTO
            {
                Name = "G2",
                QuantityItem = 5,
                DiscountType = VOU_VoucherGroupDiscountType.PERCENT
            });

            Assert.Equal(5, result.Items.Count);
            Assert.All(result.Items, x => Assert.False(x.IsAllowMultipleUsed));
            Assert.Equal(5, result.Items.Select(x => x.ItemCode).Distinct().Count());
        }

        [Fact]
        public async Task CreateWithItemsAsync_QuantityZero_ThrowsArgumentException()
        {
            using var fx = new SqliteDbFixture();

            var groupRepo = new VOU_VoucherGroupRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());
            var itemRepo = new VOU_VoucherItemRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var svc = new VOU_VoucherGroupService(fx.DbContext, groupRepo, itemRepo);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                svc.CreateWithItemsAsync(new VOU_VoucherGroupCreateWithItemsRequestDTO
                {
                    Name = "Bad",
                    QuantityItem = 0
                }));
        }

        [Fact]
        public async Task CreateWithItemsAsync_SetsIsActiveAndNumberOfUsed()
        {
            using var fx = new SqliteDbFixture();

            var groupRepo = new VOU_VoucherGroupRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());
            var itemRepo = new VOU_VoucherItemRepository(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var svc = new VOU_VoucherGroupService(fx.DbContext, groupRepo, itemRepo);

            var result = await svc.CreateWithItemsAsync(new VOU_VoucherGroupCreateWithItemsRequestDTO
            {
                Name = "G3",
                QuantityItem = 2
            });

            Assert.All(result.Items, x =>
            {
                Assert.True(x.IsActive);
                Assert.Equal(0, x.NumberOfUsed);
                Assert.False(x.IsShareToCustomer);
                Assert.Null(x.SharingMethod);
            });
        }
    }
}
