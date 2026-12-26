using MomentTrace.Core;

namespace MomentTrace.Presentation;

public static class DayReplayPresentationBuilder
{
    public static DayReplayPresentationModel Build(
        IReadOnlyList<TimelineActivity> activities,
        DateTime selectedDate,
        TimelinePresentationBuilder timelineBuilder)
    {
        var dayActivities = activities
            .Where(activity => activity.StartedAt.LocalDateTime.Date == selectedDate.Date)
            .OrderByDescending(activity => activity.StartedAt)
            .ToList();

        var frames = timelineBuilder
            .BuildSessions(dayActivities, isSortedDescending: true)
            .OrderBy(session => session.SessionStartedAt)
            .Select(session => new DayReplayFrame(
                session.Id,
                session.Title,
                session.CategoryLabel,
                session.AppName,
                session.CapturedSpan,
                session.Duration,
                session.MemoryDescription,
                session.ScreenshotPath,
                session.ThumbnailPath))
            .ToList();

        return new DayReplayPresentationModel(selectedDate.Date, frames);
    }
}
