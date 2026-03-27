using SkiaSharp;
using NetWatch.Core.Models;
using NetWatch.Rendering.Primitives;
using NetWatch.Rendering.Theme;

namespace NetWatch.Rendering.Widgets;

public static class NetworkGraphWidget
{
    public static void Draw(SKCanvas canvas, SKRect rect, DashboardState state)
    {
        // Panel background + border
        using var bgPaint = NeonTheme.FillPaint(NeonTheme.PanelFill);
        canvas.DrawRect(rect, bgPaint);
        using var borderPaint = NeonTheme.LinePaint(NeonTheme.PanelBorder, 1f);
        canvas.DrawRect(rect, borderPaint);

        const float padding = 12f;
        const float headerHeight = 22f;
        const float labelHeight = 16f;

        // Title
        DrawLabel(canvas, "NETWORK TRAFFIC", rect.Left + padding, rect.Top + headerHeight, NeonTheme.TextPrimary, 11f);

        float graphTop = rect.Top + headerHeight + 6f;
        float graphBottom = rect.Bottom - labelHeight - padding;
        var graphRect = new SKRect(rect.Left + padding, graphTop, rect.Right - padding, graphBottom);

        // Grid lines
        DrawGrid(canvas, graphRect);

        float peak = Math.Max(state.ReceiveHistory.Max(), state.SendHistory.Max());
        if (peak < 1024)
        {
            peak = 1024; // min 1 KB/s scale
        }

        double rawOffset = (DateTimeOffset.Now - state.Timestamp).TotalSeconds / state.PollIntervalSeconds;
        float scrollOffset = (float)Math.Clamp(rawOffset, 0.0, 1.0);

        LineGraphRenderer.Draw(canvas, graphRect, state.ReceiveHistory, peak, NeonTheme.GraphReceive, NeonTheme.GraphFillRx, scrollOffset);
        LineGraphRenderer.Draw(canvas, graphRect, state.SendHistory, peak, NeonTheme.GraphSend, NeonTheme.GraphFillTx, scrollOffset);

        // Legend
        float legendY = graphBottom + labelHeight;
        DrawLegendItem(canvas, graphRect.Left, legendY, NeonTheme.GraphReceive, $"RX  {FormatRate(state.ReceiveHistory.Last())}");
        DrawLegendItem(canvas, graphRect.Left + 140, legendY, NeonTheme.GraphSend, $"TX  {FormatRate(state.SendHistory.Last())}");

        // Peak label top-right
        string peakLabel = $"PEAK {FormatRate(peak)}";
        DrawLabelRight(canvas, peakLabel, rect.Right - padding, rect.Top + headerHeight, NeonTheme.TextDim, 9f);
    }

    private static void DrawGrid(SKCanvas canvas, SKRect rect)
    {
        using var gridPaint = NeonTheme.LinePaint(NeonTheme.PanelBorder, 0.5f);
        int lines = 4;
        for (int i = 1; i < lines; i++)
        {
            float y = rect.Top + rect.Height * i / lines;
            canvas.DrawLine(rect.Left, y, rect.Right, y, gridPaint);
        }
    }

    private static void DrawLegendItem(SKCanvas canvas, float x, float y, SKColor color, string text)
    {
        using var dotPaint = NeonTheme.FillPaint(color);
        canvas.DrawCircle(x + 5, y - 4, 3, dotPaint);
        using var font = NeonTheme.MonoFont(9f);
        using var tp = NeonTheme.TextPaint(color, 9f);
        canvas.DrawText(text, x + 13, y, SKTextAlign.Left, font, tp);
    }

    private static void DrawLabel(SKCanvas canvas, string text, float x, float y, SKColor color, float size)
    {
        using var font = NeonTheme.MonoFont(size);
        using var paint = NeonTheme.TextPaint(color, size);
        canvas.DrawText(text, x, y, SKTextAlign.Left, font, paint);
    }

    private static void DrawLabelRight(SKCanvas canvas, string text, float x, float y, SKColor color, float size)
    {
        using var font = NeonTheme.MonoFont(size);
        using var paint = NeonTheme.TextPaint(color, size);
        canvas.DrawText(text, x, y, SKTextAlign.Right, font, paint);
    }

    public static string FormatRate(float bytesPerSec)
    {
        if (bytesPerSec >= 1_048_576) return $"{bytesPerSec / 1_048_576:F1} MB/s";
        if (bytesPerSec >= 1024) return $"{bytesPerSec / 1024:F1} KB/s";
        return $"{bytesPerSec:F0} B/s";
    }
}
