using SkiaSharp;
using NetWatch.Rendering.Theme;

namespace NetWatch.Rendering.Primitives;

public static class LineGraphRenderer
{
    public static void Draw(
        SKCanvas canvas,
        SKRect rect,
        ReadOnlySpan<float> samples,
        float peak,
        SKColor lineColor,
        SKColor fillColor,
        float scrollOffset = 0f)
    {
        if (samples.Length < 2 || peak <= 0)
        {
            return;
        }

        float width = rect.Width;
        float height = rect.Height;
        float step = width / (samples.Length - 1);
        float shift = scrollOffset * step; // pixels to shift left
        float NormaliseY(float value) => rect.Bottom - Math.Clamp(value / peak, 0f, 1f) * height;

        canvas.Save();
        canvas.ClipRect(rect);

        using var path = new SKPath();
        using var fillPath = new SKPath();

        // Draw one extra sample to the right so scrolling never shows a gap
        int count = samples.Length + 1;
        for (int i = 0; i < count; i++)
        {
            // When i == samples.Length we repeat the last value as a "pending" point
            float value = i < samples.Length ? samples[i] : samples[^1];
            float x = rect.Left + i * step - shift;
            float y = NormaliseY(value);

            if (i == 0)
            {
                path.MoveTo(x, y);
                fillPath.MoveTo(x, rect.Bottom);
                fillPath.LineTo(x, y);
            }
            else
            {
                path.LineTo(x, y);
                fillPath.LineTo(x, y);
            }
        }

        fillPath.LineTo(rect.Left + (count - 1) * step - shift, rect.Bottom);
        fillPath.Close();

        using var fillColour = NeonTheme.FillPaint(fillColor);
        canvas.DrawPath(fillPath, fillColour);

        using var glowColour = NeonTheme.GlowPaint(lineColor.WithAlpha(80), sigma: 5f);
        canvas.DrawPath(path, glowColour);

        using var lineColour = NeonTheme.LinePaint(lineColor, 1.5f);
        canvas.DrawPath(path, lineColour);

        canvas.Restore();
    }
}
