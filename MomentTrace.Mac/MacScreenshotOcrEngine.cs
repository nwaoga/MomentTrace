using MomentTrace.Core;

namespace MomentTrace.Mac;

public sealed class MacScreenshotOcrEngine : IScreenshotOcrEngine
{
    public bool IsAvailable => false;

    public Task<string?> RecognizeTextAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        return Task.FromResult<string?>(null);
    }
}
