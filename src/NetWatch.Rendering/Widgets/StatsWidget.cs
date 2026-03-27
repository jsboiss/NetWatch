using SkiaSharp;
using NetWatch.Core.Models;
using NetWatch.Rendering.Theme;

namespace NetWatch.Rendering.Widgets;

public static class StatsWidget
{
    public static void Draw(SKCanvas canvas, SKRect rect, DashboardState state)
    {
        using var bgPaint = NeonTheme.FillPaint(NeonTheme.PanelFill);
        canvas.DrawRect(rect, bgPaint);
        using var borderPaint = NeonTheme.LinePaint(NeonTheme.PanelBorder, 1f);
        canvas.DrawRect(rect, borderPaint);

        const float padding = 12f;
        const float lineHeight = 18f;
        float x = rect.Left + padding;
        float y = rect.Top + 22f;

        DrawLabel(canvas, "SESSION STATS", x, y, NeonTheme.TextPrimary, 11f);
        y += lineHeight + 4f;

        DrawStat(canvas, x, y, rect.Width - padding * 2, "TOTAL RX", FormatBytes(state.SessionBytesReceived), NeonTheme.GraphReceive);
        y += lineHeight;
        DrawStat(canvas, x, y, rect.Width - padding * 2, "TOTAL TX", FormatBytes(state.SessionBytesSent), NeonTheme.GraphSend);
        y += lineHeight;
        DrawStat(canvas, x, y, rect.Width - padding * 2, "PEAK RX", NetworkGraphWidget.FormatRate(state.PeakReceivePerSec), NeonTheme.TextDim);
        y += lineHeight;
        DrawStat(canvas, x, y, rect.Width - padding * 2, "PEAK TX", NetworkGraphWidget.FormatRate(state.PeakSendPerSec), NeonTheme.TextDim);
        y += lineHeight + 4f;

        // Adapter list
        DrawLabel(canvas, "ADAPTERS", x, y, NeonTheme.TextPrimary, 11f);
        y += lineHeight;

        foreach (var adapter in state.Adapters)
        {
            string shortName = adapter.AdapterName.Length > 28
                ? adapter.AdapterName[..28] + "…"
                : adapter.AdapterName;

            DrawLabel(canvas, shortName, x, y, NeonTheme.TextDim, 8f);
            y += 13f;
            DrawStat(canvas, x + 8, y, rect.Width - padding * 2 - 8, "RX", NetworkGraphWidget.FormatRate(adapter.BytesReceivedPerSec), NeonTheme.GraphReceive);
            y += 13f;
            DrawStat(canvas, x + 8, y, rect.Width - padding * 2 - 8, "TX", NetworkGraphWidget.FormatRate(adapter.BytesSentPerSec), NeonTheme.GraphSend);
            y += 16f;

            if (y > rect.Bottom - 20) break;
        }

        // Timestamp
        using var font = NeonTheme.MonoFont(8f);
        using var tp = NeonTheme.TextPaint(NeonTheme.TextMuted, 8f);
        canvas.DrawText(state.Timestamp.ToString("HH:mm:ss"), rect.Right - padding, rect.Bottom - padding, SKTextAlign.Right, font, tp);
    }

    private static void DrawStat(SKCanvas canvas, float x, float y, float width, string label, string value, SKColor valueColor)
    {
        using var font = NeonTheme.MonoFont(9f);
        using var labelPaint = NeonTheme.TextPaint(NeonTheme.TextDim, 9f);
        using var valuePaint = NeonTheme.TextPaint(valueColor, 9f);
        canvas.DrawText(label, x, y, SKTextAlign.Left, font, labelPaint);
        canvas.DrawText(value, x + width, y, SKTextAlign.Right, font, valuePaint);
    }

    private static void DrawLabel(SKCanvas canvas, string text, float x, float y, SKColor color, float size)
    {
        using var font = NeonTheme.MonoFont(size);
        using var paint = NeonTheme.TextPaint(color, size);
        canvas.DrawText(text, x, y, SKTextAlign.Left, font, paint);
    }

    private static string FormatBytes(long bytes)
    {
        switch (bytes)
        {
            case >= 1_073_741_824:
                return $"{bytes / 1_073_741_824.0:F2} GB";
            case >= 1_048_576:
                return $"{bytes / 1_048_576.0:F1} MB";
            case >= 1024:
                return $"{bytes / 1024.0:F1} KB";
            default:
                return $"{bytes} B"; ;
        }
    }
}
