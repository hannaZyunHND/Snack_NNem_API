using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using Snack_NNem_BE.Data;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Tests.TestHelpers
{
    public sealed class SqliteDbFixture : IDisposable
    {
        private readonly SqliteConnection _connection;

        public ApplicationDbContext DbContext { get; }

        public SqliteDbFixture()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .EnableSensitiveDataLogging()
                .Options;

            DbContext = new ApplicationDbContext(options);
            DbContext.Database.EnsureCreated();
        }

        public void Dispose()
        {
            DbContext.Dispose();
            _connection.Dispose();
        }

        public static UserManager<ApplicationUser> CreateUserManagerMock()
        {
            // Các test hiện tại không cần thực thi UserManager thực sự.
            var store = new Mock<IUserStore<ApplicationUser>>();
            return new Mock<UserManager<ApplicationUser>>(
                store.Object,
                null!, null!, null!, null!, null!, null!, null!, null!
            ).Object;
        }

        public static IHttpContextAccessor CreateEmptyHttpContextAccessor()
        {
            return new HttpContextAccessor
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        public static IWebHostEnvironment CreateWebHostEnvironmentMock()
        {
            return new Mock<IWebHostEnvironment>().Object;
        }
    }
}

