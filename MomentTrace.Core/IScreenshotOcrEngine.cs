namespace MomentTrace.Core;

public interface IScreenshotOcrEngine
{
    bool IsAvailable { get; }

    Task<string?> RecognizeTextAsync(string imagePath, CancellationToken cancellationToken = default);
}
