namespace MomentTrace.Presentation;

public sealed record DayReplayFrame(
    long MomentId,
    string Title,
    string CategoryLabel,
    string AppName,
    string TimeLabel,
    string Duration,
    string MemoryDescription,
    string? ScreenshotPath,
    string? ThumbnailPath);
