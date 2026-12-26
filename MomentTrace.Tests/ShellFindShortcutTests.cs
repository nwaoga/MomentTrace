using Avalonia.Input;
using MomentTrace.Desktop;

namespace MomentTrace.Tests;

public sealed class ShellFindShortcutTests
{
    [Theory]
    [InlineData(Key.K, KeyModifiers.Control, false, true)]
    [InlineData(Key.F, KeyModifiers.Control, false, true)]
    [InlineData(Key.K, KeyModifiers.Meta, true, true)]
    [InlineData(Key.F, KeyModifiers.Meta, true, true)]
    [InlineData(Key.K, KeyModifiers.Control, true, false)]
    [InlineData(Key.F, KeyModifiers.Meta, false, false)]
    [InlineData(Key.K, KeyModifiers.Control | KeyModifiers.Shift, false, false)]
    [InlineData(Key.K, KeyModifiers.Meta | KeyModifiers.Alt, true, false)]
    [InlineData(Key.D1, KeyModifiers.Control, false, false)]
    public void Matches_UsesPlatformFindModifiers(Key key, KeyModifiers modifiers, bool isMac, bool expected)
    {
        Assert.Equal(expected, ShellFindShortcut.Matches(key, modifiers, isMac));
    }

    [Fact]
    public void PlaceholderHint_ShowsPlatformShortcut()
    {
        Assert.Contains("Ctrl+K", ShellFindShortcut.PlaceholderHint(isMac: false));
        Assert.Contains("⌘K", ShellFindShortcut.PlaceholderHint(isMac: true));
    }
}
