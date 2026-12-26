using MomentTrace.Core;
using MomentTrace.Storage;

namespace MomentTrace.Tests;

public sealed class ScreenshotOcrSearchTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "MomentTrace.Tests", Guid.NewGuid().ToString("N"));

    [Fact]
    public void LocalMetadataSearchProvider_MatchesScreenshotOcrText()
    {
        var activity = new TimelineActivity
        {
            AppName = "Chrome",
            WindowTitle = "Docs",
            ProcessName = "chrome",
            Kind = ActivityKind.Browser,
            StartedAt = DateTimeOffset.Now,
            EndedAt = DateTimeOffset.Now,
            ScreenshotOcrText = "Quarterly launch checklist"
        };

        Assert.True(LocalMetadataSearchProvider.Default.Matches(activity, "launch checklist", RuleBasedActivityClassifier.Default));
        Assert.False(LocalMetadataSearchProvider.Default.Matches(activity, "unrelated phrase", RuleBasedActivityClassifier.Default));
    }

    [Fact]
    public async Task SqliteActivityStore_RoundTripsScreenshotOcrText()
    {
        Directory.CreateDirectory(_root);
        var store = new SqliteActivityStore(Path.Combine(_root, "timeline.db"));
        await store.InitializeAsync();

        var id = await store.AddAsync(new TimelineActivity
        {
            AppName = "Code",
            WindowTitle = "MomentTrace",
            ProcessName = "code",
            Kind = ActivityKind.Development,
            StartedAt = DateTimeOffset.Now,
            EndedAt = DateTimeOffset.Now,
            ScreenshotPath = Path.Combine(_root, "shot.jpg")
        });

        await store.SetScreenshotOcrTextAsync(id, "local OCR sample");
        var loaded = Assert.Single(await store.QueryAsync(new TimelineQuery { Limit = 10 }));

        Assert.Equal("local OCR sample", loaded.ScreenshotOcrText);

        var searched = await store.QueryAsync(new TimelineQuery { SearchText = "OCR sample", Limit = 10 });
        Assert.Single(searched);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
        }
        catch
        {
        }
    }
}
