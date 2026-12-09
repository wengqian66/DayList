using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace DayList;

/// <summary>
/// Soft-card chrome for ContentDialogs. WinUI paints the sheet with theme brushes
/// (ContentDialogTopOverlay / ContentDialogBackground), so setting Style.Background
/// alone still looks pure white. These brushes are forced on the dialog instance.
/// </summary>
internal static class SoftUi
{
    private static readonly Windows.UI.ViewManagement.UISettings SystemSettings = new();
    public static bool AnimationsEnabled => SystemSettings.AnimationsEnabled;

    private static Color Cream => ThemeColors.Cream;
    private static Color Paper => ThemeColors.Paper;
    private static Color Line => ThemeColors.Line;
    private static Color Ink => ThemeColors.Ink;
    private static Color Muted => ThemeColors.Muted;
    private static Color Deep => ThemeColors.Deep;

    public static Style? DialogFieldStyle => StyleOf("SoftSettingsFieldStyle");

    public static Style? MenuFlyoutPresenterStyle => StyleOf("SoftMenuFlyoutPresenterStyle");

    /// <summary>
    /// The app-level brush for a palette key. Controls built here must keep this shared
    /// instance, never a copy: the palette repaints it in place when the appearance
    /// changes, and a copy would hold the previous theme until the app restarts.
    /// </summary>
    private static SolidColorBrush Shared(string paletteKey, Color fallback) =>
        ThemeColors.SharedBrush(paletteKey, fallback.R, fallback.G, fallback.B);

    public static ContentDialog CreateDialog(
        XamlRoot xamlRoot,
        string title,
        object content,
        string primaryText,
        string closeText = "取消",
        ContentDialogButton defaultButton = ContentDialogButton.Primary,
        string? secondaryText = null)
    {
        StyleContent(content);

        var shell = new Border
        {
            Background = Shared("SoftCreamBrush", Cream),
            CornerRadius = new CornerRadius(12),
            Padding = new Thickness(0),
            Child = content as UIElement
        };

        var dialog = new ContentDialog
        {
            Title = title,
            Content = shell,
            PrimaryButtonText = primaryText,
            CloseButtonText = closeText,
            DefaultButton = defaultButton,
            XamlRoot = xamlRoot,
            RequestedTheme = ElementTheme.Default,
            Background = Shared("SoftCreamBrush", Cream),
            BorderBrush = Shared("SoftLineBrush", Line),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(16),
            Foreground = Shared("SoftInkBrush", Ink)
        };

        ForceCreamResources(dialog.Resources);

        if (StyleOf("SoftDialogPrimaryButtonStyle") is Style primary)
            dialog.PrimaryButtonStyle = primary;
        else if (StyleOf("AccentButtonStyle") is Style accent)
            dialog.PrimaryButtonStyle = accent;

        if (StyleOf("SoftDialogCloseButtonStyle") is Style close)
            dialog.CloseButtonStyle = close;

        if (!string.IsNullOrEmpty(secondaryText))
        {
            dialog.SecondaryButtonText = secondaryText;
            if (StyleOf("SoftDialogCloseButtonStyle") is Style secondary)
                dialog.SecondaryButtonStyle = secondary;
        }

        return dialog;
    }

    public static TextBox CreateDialogTextBox(
        string? placeholder = null,
        bool acceptsReturn = false,
        double minHeight = 36,
        double maxHeight = 200)
    {
        var box = new TextBox
        {
            PlaceholderText = placeholder ?? "",
            AcceptsReturn = acceptsReturn,
            TextWrapping = acceptsReturn ? TextWrapping.Wrap : TextWrapping.NoWrap,
            MinHeight = minHeight,
            MaxHeight = maxHeight,
            FontSize = 14,
            RequestedTheme = ElementTheme.Default,
            Background = Shared("SoftCardBrush", Paper),
            Foreground = Shared("SoftInkBrush", Ink),
            BorderBrush = Shared("SoftLineBrush", Line),
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(10, 8, 10, 8)
        };
        if (DialogFieldStyle is Style style)
            box.Style = style;
        return box;
    }

    public static TextBlock CreateDialogBody(string text, double maxWidth = 400)
    {
        return new TextBlock
        {
            Text = text,
            TextWrapping = TextWrapping.Wrap,
            MaxWidth = maxWidth,
            FontSize = 13,
            Foreground = Shared("SoftInkBrush", Ink),
            LineHeight = 22
        };
    }


    public static void StyleComboBox(ComboBox combo)
    {
        if (combo is null)
            return;

        combo.RequestedTheme = ElementTheme.Default;
        combo.Background = Shared("SoftCardBrush", Paper);
        combo.Foreground = Shared("SoftInkBrush", Ink);
        combo.BorderBrush = Shared("SoftLineBrush", Line);
        combo.CornerRadius = new CornerRadius(14);

        // Popup reads these ThemeResources from the ComboBox's resource lookup.
        ForceComboDropDownResources(combo.Resources);

        if (StyleOf("SoftComboBoxStyle") is Style style)
            combo.Style = style;
        if (StyleOf("SoftComboBoxItemStyle") is Style itemStyle)
            combo.ItemContainerStyle = itemStyle;
    }

    /// <summary>
    /// A ComboBox builds its field and drop-down from these theme resources on the
    /// control itself, so every entry here is the shared palette brush, not a snapshot.
    /// </summary>
    private static void ForceComboDropDownResources(ResourceDictionary resources)
    {
        void Set(string key, string paletteKey, Color fallback) =>
            resources[key] = Shared(paletteKey, fallback);

        Set("ComboBoxBackground", "SoftCreamBrush", Cream);
        Set("ComboBoxBackgroundPointerOver", "SoftCreamDeepBrush", Deep);
        Set("ComboBoxBackgroundPressed", "SoftLineBrush", Line);
        Set("ComboBoxBorderBrush", "SoftLineBrush", Line);
        Set("ComboBoxBorderBrushPointerOver", "SoftLineBrush", Line);
        Set("ComboBoxDropDownBackground", "SoftCreamBrush", Cream);
        Set("ComboBoxDropDownBackgroundPointerOver", "SoftCreamDeepBrush", Deep);
        Set("ComboBoxDropDownBackgroundPointerPressed", "SoftLineBrush", Line);
        Set("ComboBoxDropDownBorderBrush", "SoftLineBrush", Line);
        Set("ComboBoxDropDownForeground", "SoftInkBrush", Ink);
        Set("ComboBoxPopupBackgroundThemeBrush", "SoftCreamBrush", Cream);
        Set("ComboBoxPopupBorderThemeBrush", "SoftLineBrush", Line);
        Set("ComboBoxPopupForegroundThemeBrush", "SoftInkBrush", Ink);
        Set("ComboBoxItemBackground", "SoftCreamBrush", Cream);
        Set("ComboBoxItemBackgroundPointerOver", "SoftCreamDeepBrush", Deep);
        Set("ComboBoxItemBackgroundPressed", "SoftLineBrush", Line);
        Set("ComboBoxItemBackgroundSelected", "SoftCreamDeepBrush", Deep);
        Set("ComboBoxItemBackgroundSelectedPointerOver", "SoftCreamDeepBrush", Deep);
        Set("ComboBoxItemBackgroundSelectedUnfocused", "SoftCreamDeepBrush", Deep);
        Set("ComboBoxItemForeground", "SoftInkBrush", Ink);
        Set("ComboBoxItemForegroundPointerOver", "SoftInkBrush", Ink);
        Set("ComboBoxItemForegroundSelected", "SoftInkBrush", Ink);
        Set("ComboBoxItemForegroundSelectedUnfocused", "SoftInkBrush", Ink);
        Set("ComboBoxItemPillFillBrush", "SoftAccentBrush", ThemeColors.Accent);
        Set("AcrylicInAppFillColorDefaultBrush", "SoftCreamBrush", Cream);
        Set("AcrylicBackgroundFillColorDefaultBrush", "SoftCreamBrush", Cream);
        Set("SolidBackgroundFillColorBaseBrush", "SoftCreamBrush", Cream);
        Set("LayerFillColorDefaultBrush", "SoftCreamBrush", Cream);
        Set("LayerFillColorAltBrush", "SoftCreamBrush", Cream);
    }

    public static void StyleMenuFlyout(MenuFlyout flyout)
    {
        if (flyout is null)
            return;

        // MenuFlyout is not a FrameworkElement — style the presenter only.
        // Cream brushes for menu surfaces live in App.xaml theme overrides.
        if (MenuFlyoutPresenterStyle is Style style)
        {
            flyout.MenuFlyoutPresenterStyle = style;
        }
        else
        {
            flyout.MenuFlyoutPresenterStyle = new Style(typeof(MenuFlyoutPresenter))
            {
                Setters =
                {
                    new Setter(Control.BackgroundProperty, Shared("SoftCreamBrush", Cream)),
                    new Setter(Control.BorderBrushProperty, Shared("SoftLineBrush", Line)),
                    new Setter(Control.BorderThicknessProperty, new Thickness(1)),
                    new Setter(Control.CornerRadiusProperty, new CornerRadius(12)),
                    new Setter(Control.PaddingProperty, new Thickness(4)),
                    new Setter(FrameworkElement.RequestedThemeProperty, ElementTheme.Default)
                }
            };
        }
    }

    private static void ForceCreamResources(ResourceDictionary resources)
    {
        void Set(string key, string paletteKey, Color fallback) =>
            resources[key] = Shared(paletteKey, fallback);

        Set("ContentDialogBackground", "SoftCreamBrush", Cream);
        Set("ContentDialogTopOverlay", "SoftCreamBrush", Cream);
        Set("ContentDialogBorderBrush", "SoftLineBrush", Line);
        Set("ContentDialogForeground", "SoftInkBrush", Ink);
        Set("ContentDialogSeparatorBorderBrush", "SoftLineBrush", Line);
        // Scrim stays neutral: it dims the window behind the sheet in every palette.
        resources["ContentDialogSmokeFill"] = new SolidColorBrush(Color.FromArgb(140, 0x3D, 0x34, 0x29));
        Set("SolidBackgroundFillColorBaseBrush", "SoftCreamBrush", Cream);
        Set("LayerFillColorAltBrush", "SoftCreamBrush", Cream);
        Set("CardBackgroundFillColorDefaultBrush", "SoftCardBrush", Paper);
        Set("CardBackgroundFillColorSecondaryBrush", "SoftCreamBrush", Cream);
        Set("TextFillColorPrimaryBrush", "SoftInkBrush", Ink);
        Set("TextFillColorSecondaryBrush", "SoftMutedInkBrush", Muted);
        Set("ButtonBackground", "SoftCreamDeepBrush", Deep);
        Set("ButtonBackgroundPointerOver", "SoftCardBrush", Paper);
        Set("ButtonBackgroundPressed", "SoftLineBrush", Line);
        Set("ButtonForeground", "SoftInkBrush", Ink);
        Set("ButtonBorderBrush", "SoftLineBrush", Line);
        Set("ControlFillColorDefaultBrush", "SoftCardBrush", Paper);
        Set("ControlFillColorSecondaryBrush", "SoftCreamDeepBrush", Deep);
        Set("TextControlBackground", "SoftCardBrush", Paper);
        Set("TextControlBackgroundFocused", "SoftCardBrush", Paper);
        Set("TextControlBorderBrush", "SoftLineBrush", Line);
        Set("TextControlForeground", "SoftInkBrush", Ink);
        Set("TextControlPlaceholderForeground", "SoftMutedInkBrush", Muted);
    }

    private static void StyleContent(object content)
    {
        switch (content)
        {
            case TextBox box:
                box.RequestedTheme = ElementTheme.Default;
                box.Background = Shared("SoftCardBrush", Paper);
                box.Foreground = Shared("SoftInkBrush", Ink);
                box.BorderBrush = Shared("SoftLineBrush", Line);
                if (box.Style is null && DialogFieldStyle is Style field)
                    box.Style = field;
                break;
            case TextBlock block:
                block.Foreground = Shared("SoftInkBrush", Ink);
                break;
            case ScrollViewer scroll when scroll.Content is not null:
                scroll.Background = Shared("SoftCreamBrush", Cream);
                StyleContent(scroll.Content);
                break;
            case Panel panel:
                panel.Background = Shared("SoftCreamBrush", Cream);
                foreach (var child in panel.Children)
                    StyleContent(child);
                break;
        }
    }

    private static Style? StyleOf(string key) =>
        Application.Current.Resources.TryGetValue(key, out var value) ? value as Style : null;
}
