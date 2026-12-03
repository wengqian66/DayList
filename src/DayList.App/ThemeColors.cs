using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace DayList;

/// <summary>
/// Shared palette colors for menus, popups and other controls built in code.
/// </summary>
internal static class ThemeColors
{
    public static Color Cream => Get("SoftCreamBrush", 0xF7, 0xF2, 0xEA);

    public static Color Deep => Get("SoftCreamDeepBrush", 0xF0, 0xE8, 0xDC);

    public static Color Paper => Get("SoftCardBrush", 0xFF, 0xFB, 0xF6);

    public static Color Ink => Get("SoftInkBrush", 0x3D, 0x34, 0x29);

    public static Color Muted => Get("SoftMutedInkBrush", 0x6B, 0x5F, 0x52);

    public static Color Line => Get("SoftLineBrush", 0xE4, 0xD8, 0xC8);

    public static Color Accent => Get("SoftAccentBrush", 0x35, 0x6C, 0x65);

    public static Color Selection => Get("SoftNavSelectedBrush", 0xE7, 0xD9, 0xC4);

    public static SolidColorBrush Brush(Color color) => new(color);

    private static Color Get(string key, byte r, byte g, byte b)
    {
        if (Application.Current is not null
            && Application.Current.Resources.TryGetValue(key, out var value)
            && value is SolidColorBrush brush)
        {
            return brush.Color;
        }

        return Color.FromArgb(255, r, g, b);
    }
}
