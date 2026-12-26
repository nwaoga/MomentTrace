using MomentTrace.Core;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage;

namespace MomentTrace.Windows;

public sealed class WindowsScreenshotOcrEngine : IScreenshotOcrEngine
{
    private const int MaxStoredCharacters = 8000;
    private readonly OcrEngine? _engine = OcrEngine.TryCreateFromUserProfileLanguages();

    public bool IsAvailable => _engine is not null;

    public async Task<string?> RecognizeTextAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        if (_engine is null || string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
        {
            return null;
        }

        cancellationToken.ThrowIfCancellationRequested();

        var file = await StorageFile.GetFileFromPathAsync(imagePath);
        using var stream = await file.OpenAsync(FileAccessMode.Read);
        var decoder = await BitmapDecoder.CreateAsync(stream);
        using var bitmap = await decoder.GetSoftwareBitmapAsync();
        var softwareBitmap = bitmap;
        SoftwareBitmap? converted = null;

        try
        {
            if (softwareBitmap.BitmapPixelFormat is not BitmapPixelFormat.Bgra8 and not BitmapPixelFormat.Gray8)
            {
                converted = SoftwareBitmap.Convert(softwareBitmap, BitmapPixelFormat.Bgra8);
                softwareBitmap = converted;
            }

            var result = await _engine.RecognizeAsync(softwareBitmap);
            var text = result.Text?.Trim() ?? string.Empty;
            if (text.Length > MaxStoredCharacters)
            {
                text = text[..MaxStoredCharacters];
            }

            return text;
        }
        finally
        {
            converted?.Dispose();
        }
    }
}
