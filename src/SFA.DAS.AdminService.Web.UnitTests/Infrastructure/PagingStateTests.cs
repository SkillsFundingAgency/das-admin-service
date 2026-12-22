using Moq;
using NUnit.Framework;
using SFA.DAS.AdminService.Web.Infrastructure;

namespace SFA.DAS.AdminService.Web.Tests.Infrastructure
{
    [TestFixture]
    public class PagingStateTests
    {
        [TestCase("Asc", "Asc")]
        [TestCase("Desc", "Desc")]
        [TestCase("asc", "Asc")]
        [TestCase("DESC", "Desc")]
        [TestCase(null, "Asc")]
        [TestCase("", "Asc")]
        [TestCase(" ", "Asc")]
        [TestCase("Invalid", "Asc")]
        [TestCase("<script>test</script>", "Asc")]
        public void SortDirection_NormalizesValues_WhenStoredOrRetrieved(
            string input, string expected)
        {
            var sessionService = new Mock<ISessionService>();

            sessionService
                .Setup(x => x.Get("Test_SortDirection"))
                .Returns(input);

            var pagingState = new PagingState(sessionService.Object, "Test")
            {
                SortDirection = input
            };

            sessionService.Verify(
                x => x.Set("Test_SortDirection", expected),
                Times.Once);

            Assert.That(pagingState.SortDirection, Is.EqualTo(expected));
        }
    }
}