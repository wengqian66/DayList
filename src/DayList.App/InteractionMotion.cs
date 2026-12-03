using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;

namespace DayList;

internal static class InteractionMotion
{
    // One storyboard owns each surface, including when navigation reverses mid-flight.
    private static readonly ConditionalWeakTable<FrameworkElement, Storyboard> Playing = new();

    public static void Reveal(FrameworkElement surface, double x = 0, double y = 0, int delayMs = 0)
    {
        if (Prepare(surface) is not Storyboard story)
            return;

        var shift = new TranslateTransform();
        surface.RenderTransform = shift;
        if (x != 0)
            Track(story, shift, "X", delayMs, (0, x), (260, 0));
        if (y != 0)
            Track(story, shift, "Y", delayMs, (0, y), (260, 0));
        Track(story, surface, "Opacity", delayMs, (0, 0.28), (190, 1));
        Begin(story);
    }

    public static void SlideVertically(FrameworkElement surface, double offset)
    {
        var story = Prepare(surface);
        if (story is null || offset == 0)
            return;

        var shift = new TranslateTransform();
        surface.RenderTransform = shift;
        Track(story, shift, "Y", 0, (0, offset), (220, 0));
        Begin(story);
    }

    public static void Sweep(FrameworkElement band)
    {
        if (Prepare(band) is not Storyboard story)
            return;

        var stretch = new ScaleTransform();
        band.RenderTransform = stretch;
        Track(story, stretch, "ScaleX", 0, (0, 0.02), (390, 1), (540, 1));
        Track(story, band, "Opacity", 0, (0, 0), (85, 0.95), (265, 0.72), (540, 0));
        Begin(story);
    }

    public static void Stop(FrameworkElement surface)
    {
        if (Playing.TryGetValue(surface, out var previous))
        {
            previous.Stop();
            Playing.Remove(surface);
        }
    }

    private static Storyboard? Prepare(FrameworkElement surface)
    {
        Stop(surface);
        if (!surface.IsLoaded || surface.Visibility != Visibility.Visible || !SoftUi.AnimationsEnabled)
            return null;

        var story = new Storyboard { FillBehavior = FillBehavior.Stop };
        Playing.Add(surface, story);
        return story;
    }

    private static void Begin(Storyboard story)
    {
        try
        {
            story.Begin();
        }
        catch (System.Runtime.InteropServices.COMException ex)
        {
            // A window may close between layout and animation startup.
            System.Diagnostics.Debug.WriteLine(ex);
        }
    }

    private static void Track(Storyboard story, DependencyObject target, string property, int delayMs,
        params (int TimeMs, double Value)[] stops)
    {
        var track = new DoubleAnimationUsingKeyFrames();
        if (delayMs > 0)
        {
            track.KeyFrames.Add(new DiscreteDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.Zero),
                Value = stops[0].Value
            });
        }
        foreach (var stop in stops)
        {
            track.KeyFrames.Add(new EasingDoubleKeyFrame
            {
                KeyTime = KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(delayMs + stop.TimeMs)),
                Value = stop.Value,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            });
        }
        Storyboard.SetTarget(track, target);
        Storyboard.SetTargetProperty(track, property);
        story.Children.Add(track);
    }
}
