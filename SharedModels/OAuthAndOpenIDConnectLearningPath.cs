namespace SharedModels;

public class OAuthAndOpenIDConnectLearningPath
{
  public readonly List<ContentMetaData> FullContents = new(4);

  public OAuthAndOpenIDConnectLearningPath()
  {
    FullContents =
    [
      Create(1, "Fundamentals of OAuth and OpenID Connect",
        "Understand delegated access, identity providers, tokens, scopes, claims, signing, and validation.",
        "oauth-openid-connect-fundamentals", "OAuthFundamentals", new DateTime(2027, 2, 28, 22, 30, 0, DateTimeKind.Utc), ["OAuth 2.0", "OpenID Connect", "Identity Provider", "JWT", "Scopes", "Claims"]),
      Create(2, "OAuth and OpenID Connect Flows",
        "Explore authorization code with PKCE, client credentials, and the historical implicit flow.",
        "oauth-openid-connect-flows", "OAuthFlows", new DateTime(2027, 3, 7, 22, 30, 0, DateTimeKind.Utc), ["OAuth 2.0", "OpenID Connect", "Authorization Code", "PKCE", "Client Credentials", "Implicit Flow"]),
      Create(3, "Securing OAuth and OpenID Connect Flows",
        "Protect sign-in flows and understand sessions, sign-out, and token revocation.",
        "oauth-openid-connect-flow-security", "OAuthSecurity", new DateTime(2027, 3, 14, 22, 30, 0, DateTimeKind.Utc), ["OAuth 2.0", "OpenID Connect", "Security", "Single Sign-On", "Revocation"]),
      Create(4, "Best Practices of OAuth and OpenID Connect",
        "Apply practical security and implementation guidance to OAuth and OpenID Connect applications.",
        "oauth-openid-connect-best-practices", "OAuthBestPractices", new DateTime(2027, 3, 21, 22, 30, 0, DateTimeKind.Utc), ["OAuth 2.0", "OpenID Connect", "Best Practices", "Security"])
    ];
  }

  private static ContentMetaData Create(sbyte order, string title, string description, string slug, string fileName, DateTime publishDate, List<string> keywords) =>
    new()
    {
      Order = order,
      Title = title,
      Description = description,
      Author = "Abdul Rahman",
      Slug = slug,
      SourcePath = $"OAuthAndOpenIDConnectDemoComponents/{slug}/{fileName}.razor",
      PosterUrl = $"image/blogs/oauth/{slug}.webp",
      ThumbnailUrl = $"image/blogs/oauth/{slug}.webp",
      ContentUrl = $"blogs/{slug}",
      IconUrl = "image/icons/oauth-and-openid-connect.webp",
      Channel = "OAuth and OpenID Connect",
      Type = "blogs",
      CreatedOn = publishDate,
      ModifiedOn = publishDate,
      Keywords = keywords
    };
}
