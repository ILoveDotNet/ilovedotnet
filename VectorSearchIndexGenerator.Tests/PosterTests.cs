using SharedModels;
using SkiaSharp;

namespace VectorSearchIndexGenerator.Tests;

public sealed class PosterTests : IDisposable
{
  private readonly string _directory = Path.Combine(AppContext.BaseDirectory, $"ilovedotnet-poster-{Guid.NewGuid():N}");
  private readonly TableOfContents _contents = new();
  private readonly ContentMetaData _article;
  private readonly DateTime _timestamp = new(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

  public PosterTests()
  {
    _article = _contents.AllContents[0];
    _article.Channel = "Poster test";
    _article.Title = "Original poster title";
    _article.Slug = "poster-test";
  }

  private string StatePath => Path.Combine(_directory, "obj", "poster.state");
  private string ImagePath(string extension) => Path.Combine(_directory, $"{_article.Slug}{extension}");
  private void Generate() => new PosterGenerator.PosterGenerator(_contents, _article.Channel, _directory, StatePath).GeneratePosters();

  [Theory]
  [InlineData(false)]
  [InlineData(true)]
  public void GeneratePosters_UsesBaselineOnCleanBuildButDetectsChangedTitle(bool legacyCache)
  {
    var baselineArticle = new TableOfContents().AllContents[0];
    _article.Title = baselineArticle.Title;
    _article.Channel = baselineArticle.Channel;
    _article.Slug = baselineArticle.Slug;
    foreach (var otherArticle in _contents.AllContents.Skip(1))
      otherArticle.Channel = "Other test channel";
    Directory.CreateDirectory(_directory);
    using var bitmap = new SKBitmap(1200, 630);
    using var png = bitmap.Encode(SKEncodedImageFormat.Png, 50);
    using var webp = bitmap.Encode(SKEncodedImageFormat.Webp, 25);
    File.WriteAllBytes(ImagePath(".png"), png.ToArray());
    File.WriteAllBytes(ImagePath(".webp"), webp.ToArray());
    File.SetLastWriteTimeUtc(ImagePath(".png"), _timestamp);
    File.SetLastWriteTimeUtc(ImagePath(".webp"), _timestamp);
    if (legacyCache)
    {
      Directory.CreateDirectory(Path.GetDirectoryName(StatePath)!);
      File.WriteAllText(StatePath, $$"""{"{{_article.Slug}}":"legacy-fingerprint"}""");
    }
    _article.ModifiedOn = DateTime.UtcNow.AddDays(7);

    Generate();

    Assert.Equal(png.ToArray(), File.ReadAllBytes(ImagePath(".png")));
    Assert.Equal(webp.ToArray(), File.ReadAllBytes(ImagePath(".webp")));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(ImagePath(".png")));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(ImagePath(".webp")));
    File.Delete(StatePath);
    _article.Title = "Changed title without a local cache";

    Generate();

    Assert.False(png.ToArray().SequenceEqual(File.ReadAllBytes(ImagePath(".png"))));
  }

  [Fact]
  public void GeneratePosters_DoesNotRewriteForPublicationDateOrUnrelatedMetadataChanges()
  {
    Generate();
    var png = File.ReadAllBytes(ImagePath(".png"));
    var webp = File.ReadAllBytes(ImagePath(".webp"));
    File.SetLastWriteTimeUtc(ImagePath(".png"), _timestamp);
    File.SetLastWriteTimeUtc(ImagePath(".webp"), _timestamp);
    File.SetLastWriteTimeUtc(StatePath, _timestamp);
    _article.Description = "Changed article text, not displayed on the poster";
    _article.ModifiedOn = DateTime.UtcNow.AddDays(7);
    Generate();
    _article.ModifiedOn = DateTime.UtcNow;
    Generate();

    Assert.Equal(png, File.ReadAllBytes(ImagePath(".png")));
    Assert.Equal(webp, File.ReadAllBytes(ImagePath(".webp")));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(ImagePath(".png")));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(ImagePath(".webp")));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(StatePath));
  }

  [Theory]
  [InlineData(true)]
  [InlineData(false)]
  public void GeneratePosters_UpdatesRenderedInputsWithoutAdvancingModifiedOn(bool changeTitle)
  {
    _article.ModifiedOn = DateTime.UtcNow.AddDays(7);
    Generate();
    var original = File.ReadAllBytes(ImagePath(".png"));
    if (changeTitle)
      _article.Title = "A different poster title";
    else
      _article.Channel = "Changed channel";

    Generate();

    Assert.False(original.SequenceEqual(File.ReadAllBytes(ImagePath(".png"))));
  }

  [Theory]
  [InlineData(".png", ".webp")]
  [InlineData(".webp", ".png")]
  public void GeneratePosters_RepairsMissingImageWithoutRewritingOtherImage(string missing, string existing)
  {
    Generate();
    var original = File.ReadAllBytes(ImagePath(missing));
    File.Delete(ImagePath(missing));
    File.SetLastWriteTimeUtc(ImagePath(existing), _timestamp);

    Generate();

    Assert.Equal(original, File.ReadAllBytes(ImagePath(missing)));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(ImagePath(existing)));
  }

  [Fact]
  public void GeneratePosters_RebuildsMissingStateWithoutRewritingIdenticalImages()
  {
    Generate();
    File.Delete(StatePath);
    File.SetLastWriteTimeUtc(ImagePath(".png"), _timestamp);
    File.SetLastWriteTimeUtc(ImagePath(".webp"), _timestamp);

    Generate();

    Assert.True(File.Exists(StatePath));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(ImagePath(".png")));
    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(ImagePath(".webp")));
  }

  [Fact]
  public void GeneratePosters_RetainsUnchangedArticleStateWhenAnotherTitleChanges()
  {
    var otherArticle = _contents.AllContents[1];
    otherArticle.Channel = _article.Channel;
    otherArticle.Slug = "other-poster";
    Generate();
    _article.Title = "Changed title";
    Generate();
    File.SetLastWriteTimeUtc(StatePath, _timestamp);

    Generate();

    Assert.Equal(_timestamp, File.GetLastWriteTimeUtc(StatePath));
  }

  public void Dispose()
  {
    if (Directory.Exists(_directory))
      Directory.Delete(_directory, recursive: true);
  }
}
