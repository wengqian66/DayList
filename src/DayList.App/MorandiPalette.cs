using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI;

namespace DayList;

internal sealed record MorandiPalette(
    string Id, string Name, uint Canvas, uint Surface, uint Paper, uint Line,
    uint Selection, uint Accent, uint Ink, uint Muted)
{
    public static IReadOnlyList<MorandiPalette> Options { get; } =
    [
        new("oat", "燕麦", 0xF7F2EA, 0xF0E8DC, 0xFFFBF6, 0xE4D8C8, 0xE7D9C4, 0x795A36, 0x3D3429, 0x5D5246),
        new("sage", "鼠尾草", 0xEEF3EE, 0xE1EAE1, 0xF9FCF9, 0xD0DDD0, 0xD2E0D3, 0x466453, 0x293A31, 0x46554C),
        new("mist", "雾蓝", 0xEDF2F7, 0xE1E9F2, 0xF9FBFD, 0xCFDAE7, 0xD0DDEC, 0x4C617B, 0x2B3748, 0x465467),
        new("rose", "干玫瑰", 0xF6EFF1, 0xEFE3E7, 0xFFFAFB, 0xE5D2D9, 0xE7D1DA, 0x805066, 0x432D37, 0x604754)
    ];

    public LinearGradientBrush CreateSwatch() => new()
    {
        StartPoint = new Point(0, 0.5),
        EndPoint = new Point(1, 0.5),
        GradientStops =
        {
            new GradientStop { Offset = 0, Color = Rgb(Surface) },
            new GradientStop { Offset = 0.36, Color = Rgb(Selection) },
            new GradientStop { Offset = 1, Color = Rgb(Accent) }
        }
    };

    public static void Apply(string? id)
    {
        var palette = Options.FirstOrDefault(option => option.Id == id) ?? Options[0];
        var resources = Application.Current.Resources;
        var canvas = Rgb(palette.Canvas);
        var surface = Rgb(palette.Surface);
        var selection = Rgb(palette.Selection);
        var accent = Rgb(palette.Accent);
        var ink = Rgb(palette.Ink);

        // Attention tint (overdue panel, AI plan chip, paused focus clock, calendar
        // marks, warning infobar). It is mixed from the palette — a deeper step than
        // the nav-selected tint, softened with the card paper — so switching the
        // appearance never leaves the previous theme's straw behind.
        var amber = Mix(Mix(selection, accent, 0.55), Rgb(palette.Paper), 0.45);
        var amberInk = Mix(accent, ink, 0.55);

        // Existing controls hold these brush instances through StaticResource.
        void Paint(Color color, params string[] keys)
        {
            foreach (var key in keys)
                ((SolidColorBrush)resources[key]).Color = color;
        }

        Paint(canvas, "SoftCreamBrush", "SoftCalendarDayBrush", "MenuFlyoutPresenterBackground",
            "MenuFlyoutItemBackground", "AcrylicInAppFillColorDefaultBrush", "AcrylicBackgroundFillColorDefaultBrush",
            "ComboBoxBackground", "ComboBoxDropDownBackground", "ComboBoxItemBackground");
        Paint(surface, "SoftCreamDeepBrush", "SoftCalendarChromeBrush", "MenuFlyoutItemBackgroundPointerOver",
            "MenuFlyoutItemBackgroundFocused", "ButtonBackgroundPointerOver", "ComboBoxBackgroundPointerOver",
            "ComboBoxDropDownBackgroundPointerOver", "ComboBoxItemBackgroundPointerOver",
            "ComboBoxItemBackgroundSelected", "ComboBoxItemBackgroundSelectedUnfocused", "SoftHeat0Brush");
        Paint(Rgb(palette.Paper), "SoftCardBrush", "SoftInfoBarSuccessBrush", "SoftInfoBarErrorBrush",
            "SoftInfoBarInformationalBrush");
        Paint(Rgb(palette.Line), "SoftLineBrush", "SoftPinCheckedBorderBrush", "MenuFlyoutPresenterBorderBrush",
            "MenuFlyoutItemBackgroundPressed", "ButtonBackgroundPressed", "ComboBoxBackgroundPressed",
            "ComboBoxBorderBrush", "ComboBoxBorderBrushPointerOver", "ComboBoxDropDownBackgroundPointerPressed",
            "ComboBoxDropDownBorderBrush", "ComboBoxItemBackgroundPressed");
        Paint(amber, "SoftAmberBrush", "SoftCalendarMarkedBrush", "SoftInfoBarWarningBrush");
        Paint(amberInk, "SoftAmberInkBrush");

        Paint(ink, "SoftInkBrush", "MenuFlyoutItemForeground", "MenuFlyoutItemForegroundPointerOver",
            "MenuFlyoutItemForegroundPressed", "ButtonForegroundPointerOver", "ButtonForegroundPressed",
            "ComboBoxDropDownForeground", "ComboBoxItemForeground", "ComboBoxItemForegroundPointerOver",
            "ComboBoxItemForegroundSelected", "ComboBoxItemForegroundSelectedUnfocused");
        Paint(Rgb(palette.Muted), "SoftMutedInkBrush", "SoftPinCheckedForegroundBrush", "SoftPlaceholderBrush",
            "ButtonForegroundDisabled");
        Paint(selection, "SoftNavSelectedBrush", "SoftPinCheckedBrush", "ComboBoxItemBackgroundSelectedPointerOver",
            "SoftHeat1Brush");
        Paint(accent, "SoftAccentBrush", "AccentButtonBackground", "ComboBoxItemPillFillBrush", "SoftHeat4Brush");
        Paint(Mix(accent, ink, 0.18), "AccentButtonBackgroundPointerOver");
        Paint(Mix(accent, ink, 0.36), "AccentButtonBackgroundPressed");
        Paint(Mix(selection, accent, 0.25), "SoftClockHoverBrush");
        Paint(Mix(selection, accent, 0.42), "SoftClockPressedBrush", "SoftHeat2Brush");
        Paint(Mix(selection, accent, 0.70), "SoftHeat3Brush");
        Paint(Color.FromArgb(0x28, accent.R, accent.G, accent.B), "SoftHeatLineBrush");
        Paint(Color.FromArgb(0x20, ink.R, ink.G, ink.B), "SoftNavHoverBrush");
        Paint(Color.FromArgb(0x36, ink.R, ink.G, ink.B), "SoftNavPressedBrush");
        Paint(Color.FromArgb(0x30, accent.R, accent.G, accent.B), "SoftCountBrush");
        Paint(Color.FromArgb(0x66, accent.R, accent.G, accent.B), "TextControlSelectionHighlightColor");
        Paint(Color.FromArgb(0x30, accent.R, accent.G, accent.B), "SoftDropTargetBrush");

        var workspace = ((LinearGradientBrush)resources["SoftWorkspaceGradient"]).GradientStops;
        workspace[0].Color = Rgb(palette.Paper);
        workspace[1].Color = canvas;
        workspace[2].Color = surface;
        var sidebar = ((LinearGradientBrush)resources["SoftSidebarGradient"]).GradientStops;
        sidebar[0].Color = surface;
        sidebar[1].Color = Mix(surface, selection, 0.52);

        // Completion sweep: accent fading into the attention tint.
        var sweep = ((LinearGradientBrush)resources["SoftSweepGradient"]).GradientStops;
        sweep[0].Color = Color.FromArgb(0x53, accent.R, accent.G, accent.B);
        sweep[1].Color = Color.FromArgb(0x30, accent.R, accent.G, accent.B);
        sweep[2].Color = Color.FromArgb(0x60, amber.R, amber.G, amber.B);
        sweep[3].Color = Color.FromArgb(0x00, amber.R, amber.G, amber.B);
    }

    private static Color Rgb(uint value) => Color.FromArgb(255, (byte)(value >> 16), (byte)(value >> 8), (byte)value);

    private static Color Mix(Color start, Color end, double amount)
    {
        byte Channel(byte from, byte to) => (byte)Math.Round(from + (to - from) * amount);
        return Color.FromArgb(255, Channel(start.R, end.R), Channel(start.G, end.G), Channel(start.B, end.B));
    }
}
