using Microsoft.AspNetCore.Http;
using Moq;
using Snack_NNem_BE.DTOs.CMS.POST_Posts;
using Snack_NNem_BE.DTOs.UploadService;
using Snack_NNem_BE.Models;
using Snack_NNem_BE.Repositories;
using Snack_NNem_BE.Services.CMS;
using Snack_NNem_BE.Tests.TestHelpers;
using Xunit;

namespace Snack_NNem_BE.Tests.Services
{
    public class POST_PostServiceTests
    {
        private static IFormFile CreateFakeFormFile(string fileName)
        {
            var bytes = "fake"u8.ToArray();
            var ms = new MemoryStream(bytes);
            return new FormFile(ms, 0, ms.Length, "file", fileName)
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/png"
            };
        }

        [Fact]
        public async Task CreateWithFileAndListCategoryAsync_CreatesPost_AndLinksCategories()
        {
            using var fx = new SqliteDbFixture();
            var postRepo = new BaseRepository<POST_Post>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());
            var postInCategoryRepo = new BaseRepository<POST_PostInCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var uploadMock = new Mock<IUploadService>();
            uploadMock
                .Setup(x => x.UploadSingleAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new UploadServiceResponse<UploadSingleResponseDTO>
                {
                    Success = true,
                    Data = new UploadSingleResponseDTO { Success = true, ImageUrl = "/post/avatar.png" }
                });

            var svc = new POST_PostService(postRepo, postInCategoryRepo, uploadMock.Object);
            var result = await svc.CreateWithFileAndListCategoryAsync(new POST_PostCreateWithFileAndListCategoryRequestDTO
            {
                Name = "Post A",
                avatarFile = CreateFakeFormFile("a.png"),
                PostCategoryIds = new List<int> { 1, 2 }
            });

            Assert.NotNull(result.Post);
            Assert.Equal("/post/avatar.png", result.Post!.pathAvatar);
            Assert.Equal(2, result.PostCategoryIds.Count);
            Assert.Equal(2, fx.DbContext.POST_PostInCategories.Count(x => x.PostId == result.Post.Id));
        }

        [Fact]
        public async Task UpdateWithFileAndListCategoryAsync_ReplacesCategoryLinks_AndKeepsAvatarWhenNoNewFile()
        {
            using var fx = new SqliteDbFixture();
            var postRepo = new BaseRepository<POST_Post>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());
            var postInCategoryRepo = new BaseRepository<POST_PostInCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var seed = await postRepo.CreateAsync(new POST_Post
            {
                Name = "Seed Post",
                pathAvatar = "/old/avatar.png"
            });
            await postInCategoryRepo.CreateMultipleAsync(new List<POST_PostInCategory>
            {
                new() { PostId = seed.Id, PostCategoryId = 9, IsMainCategory = true }
            });

            var uploadMock = new Mock<IUploadService>();
            var svc = new POST_PostService(postRepo, postInCategoryRepo, uploadMock.Object);
            var updated = await svc.UpdateWithFileAndListCategoryAsync(new POST_PostUpdateWithFileAndListCategoryRequestDTO
            {
                Id = seed.Id,
                Name = "Updated Post",
                newerAvatar = null,
                PostCategoryIds = new List<int> { 5 }
            });

            Assert.NotNull(updated);
            Assert.Equal("/old/avatar.png", updated!.Post!.pathAvatar);
            var links = fx.DbContext.POST_PostInCategories.Where(x => x.PostId == seed.Id).ToList();
            Assert.Single(links);
            Assert.Equal(5, links[0].PostCategoryId);
        }

        [Fact]
        public async Task GetByIdWithListCategoryAsync_ReturnsPostCategoryIds()
        {
            using var fx = new SqliteDbFixture();
            var postRepo = new BaseRepository<POST_Post>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());
            var postInCategoryRepo = new BaseRepository<POST_PostInCategory>(
                fx.DbContext,
                SqliteDbFixture.CreateUserManagerMock(),
                SqliteDbFixture.CreateEmptyHttpContextAccessor(),
                SqliteDbFixture.CreateWebHostEnvironmentMock());

            var post = await postRepo.CreateAsync(new POST_Post { Name = "P1" });
            await postInCategoryRepo.CreateMultipleAsync(new List<POST_PostInCategory>
            {
                new() { PostId = post.Id, PostCategoryId = 7, IsMainCategory = true },
                new() { PostId = post.Id, PostCategoryId = 8, IsMainCategory = false }
            });

            var uploadMock = new Mock<IUploadService>();
            var svc = new POST_PostService(postRepo, postInCategoryRepo, uploadMock.Object);
            var result = await svc.GetByIdWithListCategoryAsync(post.Id);

            Assert.NotNull(result);
            Assert.Equal(2, result!.PostCategoryIds.Count);
            Assert.Contains(7, result.PostCategoryIds);
            Assert.Contains(8, result.PostCategoryIds);
        }
    }
}

