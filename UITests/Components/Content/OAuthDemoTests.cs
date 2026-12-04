using OAuthAndOpenIDConnectDemoComponents;

namespace UITests.Components.Content;

public class OAuthDemoTests
{
  [Fact]
  public void WalkthroughMovesThroughTheExchange()
  {
    using var ctx = new BunitContext();
    var demo = ctx.Render<AuthorizationCodeWalkthrough>();
    Assert.Contains("derives a challenge", demo.Markup);

    demo.FindAll("button").Single(button => button.TextContent == "Next").Click();
    Assert.Contains("browser carries the authorization request", demo.Markup);
    demo.FindAll("button").Single(button => button.TextContent == "Previous").Click();
    Assert.Contains("derives a challenge", demo.Markup);
  }

  [Fact]
  public void DiscoveryOffersAnOfflineExample()
  {
    using var ctx = new BunitContext();
    var demo = ctx.Render<DiscoveryDemo>();
    demo.FindAll("button")[0].Click();
    Assert.Contains("Fictional example", demo.Find("[role=status]").TextContent);
    Assert.Contains("https://identity.example/keys", demo.Markup);
    Assert.Contains("example-key", demo.Markup);
  }

  [Fact]
  public void FictionalJwtIsClearlyNotValidated()
  {
    using var ctx = new BunitContext();
    var demo = ctx.Render<FictionalJwtDemo>();
    Assert.Contains("prepared header and payload", demo.Markup);
    Assert.Contains("does not decode an arbitrary token", demo.Markup);
    demo.Find("button").Click();
    Assert.Contains("example-api", demo.Markup);
    Assert.Contains("not proof that this token is valid", demo.Markup);
  }

  [Fact]
  public void ApiDistinguishesAuthenticationAndAuthorization()
  {
    using var ctx = new BunitContext();
    var demo = ctx.Render<ApiAuthorizationDemo>();
    var send = demo.Find("button");
    send.Click();
    Assert.Contains("200 OK", demo.Find("[role=status]").TextContent);

    demo.FindAll("input")[0].Change(false);
    send.Click();
    Assert.Contains("403 Forbidden", demo.Find("[role=status]").TextContent);

    demo.Find("select").Change("invalid");
    send.Click();
    Assert.Contains("401 Unauthorized", demo.Find("[role=status]").TextContent);
    demo.Find("select").Change("missing");
    send.Click();
    Assert.Contains("no token", demo.Find("[role=status]").TextContent);
  }

  [Fact]
  public void TamperingFailsSignatureCheckAndRestoreSucceeds()
  {
    using var ctx = new BunitContext();
    var demo = ctx.Render<SignatureTamperingDemo>();
    Assert.Contains("matches the original", demo.Find("[role=status]").TextContent);
    demo.FindAll("button")[0].Click();
    Assert.Contains("fails for the changed token", demo.Find("[role=status]").TextContent);
    demo.FindAll("button")[1].Click();
    Assert.Contains("matches the original", demo.Find("[role=status]").TextContent);
  }

  [Fact]
  public void LogoutAndRevocationRemainSeparateUntilExpiry()
  {
    using var ctx = new BunitContext();
    var demo = ctx.Render<LogoutRevocationDemo>();
    var buttons = demo.FindAll("button");
    buttons[0].Click();
    Assert.Contains("Application session: ended", demo.Find("dl").TextContent);
    Assert.Contains("Provider session: active", demo.Find("dl").TextContent);
    buttons[2].Click();
    Assert.Contains("Token at provider: revoked", demo.Find("dl").TextContent);
    Assert.Contains("may still accept", demo.Find("dl").TextContent);
    buttons[3].Click();
    Assert.Contains("rejects expired token", demo.Find("dl").TextContent);
    buttons[4].Click();
    Assert.Contains("Token at provider: not revoked", demo.Find("dl").TextContent);
  }
}
