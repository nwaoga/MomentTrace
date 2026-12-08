using Avalonia;
using Avalonia.Controls;

namespace MomentTrace.Desktop.Controls;

public sealed class DeferredImage : Image
{
    public static readonly StyledProperty<string?> SourcePathProperty =
        AvaloniaProperty.Register<DeferredImage, string?>(nameof(SourcePath));

    private bool _isAttached;

    static DeferredImage()
    {
        SourcePathProperty.Changed.AddClassHandler<DeferredImage>((image, _) => image.UpdateSource());
    }

    public string? SourcePath
    {
        get => GetValue(SourcePathProperty);
        set => SetValue(SourcePathProperty, value);
    }

    protected override void OnAttachedToVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _isAttached = true;
        UpdateSource();
    }

    protected override void OnDetachedFromVisualTree(Avalonia.VisualTreeAttachmentEventArgs e)
    {
        _isAttached = false;
        ImageBitmap.Replace(this, null);
        base.OnDetachedFromVisualTree(e);
    }

    private void UpdateSource()
    {
        if (!_isAttached)
        {
            return;
        }

        ImageBitmap.Replace(this, ImageBitmap.Load(SourcePath));
    }
}
