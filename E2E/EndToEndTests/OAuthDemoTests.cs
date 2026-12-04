using EndToEndTests.Utilities;
using Microsoft.Playwright;

namespace EndToEndTests;

[TestFixture]
public class OAuthDemoTests : BaseTest
{
  [Test]
  public async Task SignOutReturnsToTheOAuthArticleAsync()
  {
    await Page.GotoAsync($"{BaseUrl}/blogs/oauth-openid-connect-flows/");
    var demo = Page.GetByRole(AriaRole.Region, new() { Name = "Sign in and explore an access token interactive example" });
    await demo.GetByRole(AriaRole.Button, new() { Name = "Sign in with Duende" }).ClickAsync();
    await Page.GetByPlaceholder("Username").FillAsync("alice");
    await Page.GetByPlaceholder("Password").FillAsync("alice");
    await Page.GetByRole(AriaRole.Button, new() { Name = "Login", Exact = true }).ClickAsync();
    await Expect(demo.GetByRole(AriaRole.Button, new() { Name = "Sign out", Exact = true })).ToBeVisibleAsync();

    await demo.GetByRole(AriaRole.Button, new() { Name = "Sign out", Exact = true }).ClickAsync();
    var returnLink = Page.GetByRole(AriaRole.Link, new() { Name = "here", Exact = true });
    var signIn = demo.GetByRole(AriaRole.Button, new() { Name = "Sign in with Duende" });
    await Expect(returnLink.Or(signIn).First).ToBeVisibleAsync();
    if (await returnLink.IsVisibleAsync())
      await returnLink.ClickAsync();

    await Expect(Page).ToHaveURLAsync(new Regex("/blogs/oauth-openid-connect-flows/"));
    await Expect(signIn).ToBeVisibleAsync();
  }
}
