using Avalonia.Controls;
using Avalonia.Media.Imaging;
using System.IO;

namespace MomentTrace.Desktop.Controls;

internal static class ImageBitmap
{
    public static Bitmap? Load(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return null;
        }

        try
        {
            return new Bitmap(path);
        }
        catch
        {
            return null;
        }
    }

    // Each image owns its bitmap. Clear the source before releasing it.
    public static void Replace(Image image, Bitmap? bitmap)
    {
        var previousBitmap = image.Source as Bitmap;
        image.Source = bitmap;
        previousBitmap?.Dispose();
    }
}
