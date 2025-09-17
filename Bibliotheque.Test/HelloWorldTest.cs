using Bibliotheque.Test.Utilities;

namespace Bibliotheque.Test
{
    public class HelloWorldTest
    {
        [Fact]
        public async Task Works()
        {
            var api = new BibliothequeApiFixture();
            var response = await api.CreateDefaultClient().GetAsync("Bibliotheque", TestContext.Current.CancellationToken);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

            Assert.Equal("Hello, world", content);
        }
    }
}
