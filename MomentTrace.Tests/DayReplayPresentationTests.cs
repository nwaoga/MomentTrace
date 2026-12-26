using MomentTrace.Core;
using MomentTrace.Presentation;

namespace MomentTrace.Tests;

public sealed class DayReplayPresentationTests
{
    private readonly TimelinePresentationBuilder _timelineBuilder = new(
        RuleBasedActivityClassifier.Default,
        RuleBasedSessionSummarizer.Default);

    [Fact]
    public void Build_OrdersSelectedDayMomentsChronologically()
    {
        var activities = new[]
        {
            Activity(2, "Chrome", "Later tab", LocalTime(2026, 12, 26, 11), screenshot: "later.png"),
            Activity(1, "Code", "Earlier edit", LocalTime(2026, 12, 26, 9), screenshot: "earlier.png"),
            Activity(3, "Code", "Next day", LocalTime(2026, 12, 27, 9), screenshot: "nextday.png")
        };

        var model = DayReplayPresentationBuilder.Build(activities, new DateTime(2026, 12, 26), _timelineBuilder);

        Assert.Equal(2, model.Frames.Count);
        Assert.Equal(1, model.Frames[0].MomentId);
        Assert.Equal(2, model.Frames[1].MomentId);
        Assert.Equal("earlier.png", model.Frames[0].ScreenshotPath);
    }

    [Fact]
    public void Build_ReturnsEmptyFrames_WhenSelectedDayHasNoActivity()
    {
        var activities = new[]
        {
            Activity(1, "Code", "Other day", LocalTime(2026, 12, 25, 9))
        };

        var model = DayReplayPresentationBuilder.Build(activities, new DateTime(2026, 12, 26), _timelineBuilder);

        Assert.Empty(model.Frames);
    }

    private static TimelineActivity Activity(
        long id,
        string app,
        string title,
        DateTimeOffset startedAt,
        string? screenshot = null)
    {
        var start = startedAt;
        return new TimelineActivity
        {
            Id = id,
            AppName = app,
            ProcessName = app,
            WindowTitle = title,
            Kind = ActivityKind.App,
            StartedAt = start,
            EndedAt = start.AddMinutes(8),
            ScreenshotPath = screenshot
        };
    }

    private static DateTimeOffset LocalTime(int year, int month, int day, int hour)
    {
        var local = new DateTime(year, month, day, hour, 0, 0, DateTimeKind.Local);
        return new DateTimeOffset(local);
    }
}
