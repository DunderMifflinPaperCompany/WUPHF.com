using WuphfWeb.Services;
using Xunit;

namespace WuphfWeb.Tests
{
    public class DeliveryServiceTests
    {
        [Theory]
        [InlineData("Email", "Email sent to all contacts:")]
        [InlineData("sMs", "Text message broadcast:")]
        [InlineData("CarrierPigeon", "CarrierPigeon notification:")]
        public async Task SimulateChannelAsync_FormatsMessageForKnownAndUnknownChannels(
            string channel, string expectedLabel)
        {
            const string message = "Conference room in five.";
            var service = new NotificationService();

            var notification = await service.SimulateChannelAsync(channel, message);

            Assert.EndsWith($" {expectedLabel} {message}", notification);
        }

        [Fact]
        public async Task PrintWuphfAsync_IncludesAuthorAndMultilineMessage()
        {
            const string content = "Conference room in five.\nBring your notes.";
            const string author = "Test author";
            var service = new PrinterService();

            var output = await service.PrintWuphfAsync(content, author);
            var normalizedOutput = output.ReplaceLineEndings("\n");

            Assert.Contains($"\nFrom: {author}\n", normalizedOutput);
            Assert.Contains($"\n\n{content}\n\n", normalizedOutput);
        }
    }
}
