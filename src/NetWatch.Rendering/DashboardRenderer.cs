using SkiaSharp;
using NetWatch.Core.Models;
using NetWatch.Rendering.Theme;
using NetWatch.Rendering.Widgets;

namespace NetWatch.Rendering;

public sealed class DashboardRenderer
{
    public void Draw(SKCanvas canvas, int width, int height, DashboardState state)
    {
        canvas.Clear(NeonTheme.Background);

        const float padding = 8f;
        const float statsWidth = 220f;

        var graphRect = new SKRect(
            padding,
            padding,
            width - statsWidth - padding * 2,
            height - padding
        );

        var statsRect = new SKRect(
            width - statsWidth - padding,
            padding,
            width - padding,
            height - padding
        );

        NetworkGraphWidget.Draw(canvas, graphRect, state);
        StatsWidget.Draw(canvas, statsRect, state);
    }
}
