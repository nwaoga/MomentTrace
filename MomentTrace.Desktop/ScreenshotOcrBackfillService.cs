using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MomentTrace.Core;

namespace MomentTrace.Desktop;

internal sealed class ScreenshotOcrBackfillService(IActivityStore store, IScreenshotOcrEngine engine)
{
    private const int BatchSize = 3;
    private readonly IActivityStore _store = store;
    private readonly IScreenshotOcrEngine _engine = engine;

    public async Task<bool> ProcessBatchAsync(CancellationToken cancellationToken = default)
    {
        if (!_engine.IsAvailable)
        {
            return false;
        }

        var activities = await _store.QueryAsync(new TimelineQuery { Limit = 1500 }, cancellationToken);
        var pending = activities
            .Where(activity => activity.ScreenshotOcrText is null && !string.IsNullOrWhiteSpace(activity.ScreenshotPath))
            .Take(BatchSize)
            .ToList();

        var updated = false;
        foreach (var activity in pending)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var path = activity.ScreenshotPath!;
            if (!File.Exists(path))
            {
                await _store.SetScreenshotOcrTextAsync(activity.Id, string.Empty, cancellationToken);
                updated = true;
                continue;
            }

            try
            {
                var text = await _engine.RecognizeTextAsync(path, cancellationToken);
                if (text is null)
                {
                    continue;
                }

                await _store.SetScreenshotOcrTextAsync(activity.Id, text, cancellationToken);
                updated = true;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                // Leave the row pending so a later pass can retry a transient OCR failure.
            }
        }

        return updated;
    }
}
