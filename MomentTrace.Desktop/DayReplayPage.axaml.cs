using System;
using System.Collections.Generic;
using System.IO;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Threading;
using MomentTrace.Desktop.Controls;
using MomentTrace.Presentation;

namespace MomentTrace.Desktop;

public partial class DayReplayPage : UserControl
{
    private readonly DispatcherTimer _playTimer = new() { Interval = TimeSpan.FromMilliseconds(1400) };
    private IReadOnlyList<DayReplayFrame> _frames = [];
    private int _index;
    private bool _isPlaying;
    private bool _isUpdatingSlider;

    public DayReplayPage()
    {
        InitializeComponent();
        _playTimer.Tick += (_, _) => AdvancePlayback();
    }

    public event Action<long>? OpenMomentRequested;

    public void Load(DayReplayPresentationModel model, string dateLabel)
    {
        var previousMomentId = CurrentFrame?.MomentId;
        _frames = model.Frames;
        ReplayDateText.Text = dateLabel;
        ReplayLeadText.Text = _frames.Count == 0
            ? "Scrub through captured moments from this day."
            : $"{_frames.Count} captured moment{(_frames.Count == 1 ? string.Empty : "s")} · use the slider or arrow keys";

        var hasFrames = _frames.Count > 0;
        ReplayEmptyState.IsVisible = !hasFrames;
        ReplayPlayerCard.IsVisible = hasFrames;
        ReplayControls.IsVisible = hasFrames;
        ReplaySlider.IsEnabled = hasFrames;
        PlayButton.IsEnabled = hasFrames;

        if (!hasFrames)
        {
            StopPlayback();
            _index = 0;
            ClearPreview();
            ReplayTitleText.Text = "No moment selected";
            ReplayMetaText.Text = "Captured moment";
            ReplayDescriptionText.Text = string.Empty;
            ReplayIndexText.Text = "0 / 0";
            ReplayStartText.Text = "--:--";
            ReplayEndText.Text = "--:--";
            SetSliderValue(0, 0);
            return;
        }

        var restoredIndex = previousMomentId is long momentId
            ? IndexOf(momentId)
            : 0;
        _index = restoredIndex >= 0 ? restoredIndex : 0;
        ReplayStartText.Text = _frames[0].TimeLabel;
        ReplayEndText.Text = _frames[^1].TimeLabel;
        SetSliderValue(0, _frames.Count - 1);
        ShowFrame(_index);
    }

    public void Previous()
    {
        if (_frames.Count == 0)
        {
            return;
        }

        StopPlayback();
        ShowFrame(Math.Max(0, _index - 1));
    }

    public void Next()
    {
        if (_frames.Count == 0)
        {
            return;
        }

        ShowFrame(Math.Min(_frames.Count - 1, _index + 1));
        if (_index >= _frames.Count - 1)
        {
            StopPlayback();
        }
    }

    public void TogglePlayback()
    {
        if (_frames.Count == 0)
        {
            return;
        }

        if (_isPlaying)
        {
            StopPlayback();
            return;
        }

        if (_index >= _frames.Count - 1)
        {
            ShowFrame(0);
        }

        _isPlaying = true;
        PlayButton.Content = "Pause";
        _playTimer.Start();
    }

    public void StopPlayback()
    {
        _isPlaying = false;
        _playTimer.Stop();
        PlayButton.Content = "Play";
    }

    public void DisposePreview()
    {
        StopPlayback();
        ImageBitmap.Replace(ReplayPreviewImage, null);
    }

    private DayReplayFrame? CurrentFrame =>
        _index >= 0 && _index < _frames.Count ? _frames[_index] : null;

    private void AdvancePlayback()
    {
        if (_index >= _frames.Count - 1)
        {
            StopPlayback();
            return;
        }

        ShowFrame(_index + 1);
        if (_index >= _frames.Count - 1)
        {
            StopPlayback();
        }
    }

    private void ShowFrame(int index)
    {
        if (_frames.Count == 0)
        {
            return;
        }

        _index = Math.Clamp(index, 0, _frames.Count - 1);
        var frame = _frames[_index];
        ReplayTitleText.Text = frame.Title;
        ReplayMetaText.Text = $"{frame.TimeLabel} · {frame.Duration} · {frame.CategoryLabel} · {frame.AppName}";
        ReplayDescriptionText.Text = frame.MemoryDescription;
        ReplayIndexText.Text = $"{_index + 1} / {_frames.Count}";
        SetSliderValue(_index, _frames.Count - 1);

        var previewPath = ExistingPath(frame.ScreenshotPath) ?? ExistingPath(frame.ThumbnailPath);
        var bitmap = ImageBitmap.Load(previewPath);
        ImageBitmap.Replace(ReplayPreviewImage, bitmap);
        ReplayPreviewImage.IsVisible = bitmap is not null;
        ReplayFallbackPanel.IsVisible = bitmap is null;
        ReplayFallbackTitleText.Text = frame.Title;
        ReplayFallbackDetailText.Text = bitmap is null
            ? "No screenshot was stored for this moment. The rest of the day can still be replayed."
            : frame.MemoryDescription;
    }

    private void SetSliderValue(double value, double maximum)
    {
        _isUpdatingSlider = true;
        ReplaySlider.Maximum = Math.Max(0, maximum);
        ReplaySlider.Value = value;
        _isUpdatingSlider = false;
    }

    private int IndexOf(long momentId)
    {
        for (var i = 0; i < _frames.Count; i++)
        {
            if (_frames[i].MomentId == momentId)
            {
                return i;
            }
        }

        return -1;
    }

    private void ClearPreview()
    {
        ImageBitmap.Replace(ReplayPreviewImage, null);
        ReplayPreviewImage.IsVisible = false;
        ReplayFallbackPanel.IsVisible = false;
    }

    private static string? ExistingPath(string? path) =>
        !string.IsNullOrWhiteSpace(path) && File.Exists(path) ? path : null;

    private void ReplaySlider_ValueChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (_isUpdatingSlider || _frames.Count == 0)
        {
            return;
        }

        StopPlayback();
        ShowFrame((int)Math.Round(e.NewValue));
    }

    private void PreviousButton_Click(object? sender, RoutedEventArgs e) => Previous();

    private void NextButton_Click(object? sender, RoutedEventArgs e)
    {
        StopPlayback();
        Next();
    }

    private void PlayButton_Click(object? sender, RoutedEventArgs e) => TogglePlayback();

    private void OpenMomentButton_Click(object? sender, RoutedEventArgs e)
    {
        if (CurrentFrame is { } frame)
        {
            StopPlayback();
            OpenMomentRequested?.Invoke(frame.MomentId);
        }
    }
}
