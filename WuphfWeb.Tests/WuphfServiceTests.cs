using Microsoft.EntityFrameworkCore;
using WuphfWeb.Data;
using WuphfWeb.Models;
using WuphfWeb.Services;
using Xunit;

namespace WuphfWeb.Tests
{
    public class WuphfServiceTests : IDisposable
    {
        private readonly WuphfDbContext _context = new(
            new DbContextOptionsBuilder<WuphfDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options);

        private readonly WuphfService _service;

        public WuphfServiceTests()
        {
            _service = new WuphfService(_context);
        }

        [Fact]
        public async Task GetRecentWuphfsAsync_ReturnsNewestFiftyInOrder()
        {
            var start = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            _context.Wuphfs.AddRange(Enumerable.Range(1, 51).Select(index => new Wuphf
            {
                Id = 52 - index,
                Content = $"Message {index}",
                AuthorName = "Test author",
                CreatedAt = start.AddMinutes(index)
            }));
            await _context.SaveChangesAsync(TestContext.Current.CancellationToken);

            var recent = await _service.GetRecentWuphfsAsync();

            Assert.Equal(Enumerable.Range(2, 50).Reverse().Select(index => start.AddMinutes(index)),
                recent.Select(wuphf => wuphf.CreatedAt));
        }

        [Fact]
        public async Task Reactions_PersistCountsForAnExistingWuphf()
        {
            var created = await _service.CreateWuphfAsync("Hello", "Test author", new List<string>());

            Assert.True(await _service.LikeWuphfAsync(created.Id));
            Assert.True(await _service.LikeWuphfAsync(created.Id));

            _context.ChangeTracker.Clear();
            Assert.True(await _service.RewuphfAsync(created.Id));

            _context.ChangeTracker.Clear();
            var stored = await _context.Wuphfs.FindAsync(new object[] { created.Id }, TestContext.Current.CancellationToken);
            Assert.NotNull(stored);
            Assert.Equal(2, stored.Likes);
            Assert.Equal(1, stored.Rewuphfs);
        }

        [Fact]
        public async Task Reactions_ReturnFalseForAnUnknownWuphf()
        {
            Assert.False(await _service.LikeWuphfAsync(1));
            Assert.False(await _service.RewuphfAsync(1));
        }

        [Fact]
        public async Task GetWuphfAsync_IncludesPersistedReplies()
        {
            var created = await _service.CreateWuphfAsync("Hello", "Test author", new List<string>());
            await _service.AddReplyAsync(created.Id, "Thanks!", "Test responder");

            _context.ChangeTracker.Clear();
            var stored = await _service.GetWuphfAsync(created.Id);

            Assert.NotNull(stored);
            var reply = Assert.Single(stored.Replies);
            Assert.Equal("Thanks!", reply.Content);
            Assert.Equal("Test responder", reply.AuthorName);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
