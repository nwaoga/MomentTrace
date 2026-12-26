using Avalonia.Input;

namespace MomentTrace.Desktop;

internal static class ShellFindShortcut
{
    public static bool Matches(Key key, KeyModifiers modifiers, bool isMac)
    {
        if (key is not (Key.F or Key.K))
        {
            return false;
        }

        if ((modifiers & (KeyModifiers.Alt | KeyModifiers.Shift)) != 0)
        {
            return false;
        }

        if (isMac)
        {
            // Keep Control+K available for macOS text editing (kill to end of line).
            return (modifiers & KeyModifiers.Meta) != 0
                && (modifiers & KeyModifiers.Control) == 0;
        }

        return (modifiers & KeyModifiers.Control) != 0
            && (modifiers & KeyModifiers.Meta) == 0;
    }

    public static string PlaceholderHint(bool isMac) =>
        isMac
            ? "Search moments, sessions, apps, websites, or screenshot text…  ⌘K"
            : "Search moments, sessions, apps, websites, or screenshot text…  Ctrl+K";
}
