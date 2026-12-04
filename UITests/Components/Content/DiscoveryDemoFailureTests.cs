using System.Net;
using System.Reflection;
using OAuthAndOpenIDConnectDemoComponents;

namespace UITests.Components.Content;

public class DiscoveryDemoFailureTests
{
  [Theory]
  [InlineData("[]")]
  [InlineData("null")]
  public async Task NonObjectSigningKeyResponseShowsAnError(string response)
  {
    using var ctx = new BunitContext();
    var demo = ctx.Render<DiscoveryDemo>();
    var field = typeof(DiscoveryDemo).GetField("_http", BindingFlags.Instance | BindingFlags.NonPublic)!;
    ((HttpClient)field.GetValue(demo.Instance)!).Dispose();
    field.SetValue(demo.Instance, new HttpClient(new DiscoveryHandler(response)));

    await demo.FindAll("button")[1].ClickAsync();

    Assert.Contains("does not contain a key set", demo.Find("[role=status]").TextContent);
  }

  private sealed class DiscoveryHandler(string response) : HttpMessageHandler
  {
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
      var content = request.RequestUri!.AbsolutePath.EndsWith("openid-configuration", StringComparison.Ordinal)
        ? """{"issuer":"https://demo.duendesoftware.com","jwks_uri":"https://demo.duendesoftware.com/keys"}"""
        : response;
      return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(content) });
    }
  }
}
