using SkiaSharp;

namespace NetWatch.Rendering.Theme;

public static class NeonTheme
{
    public static readonly SKColor Background   = new(0xFF0A0E14);
    public static readonly SKColor PanelBorder  = new(0xFF1A2530);
    public static readonly SKColor PanelFill    = new(0xFF0D1219);
    public static readonly SKColor TextPrimary  = new(0xFF00FF88);
    public static readonly SKColor TextDim      = new(0xFF3A6B50);
    public static readonly SKColor TextMuted    = new(0xFF1E3D2C);
    public static readonly SKColor GraphReceive = new(0xFF00FF88);
    public static readonly SKColor GraphSend    = new(0xFF00BFFF);
    public static readonly SKColor GraphFillRx  = new(0x2200FF88);
    public static readonly SKColor GraphFillTx  = new(0x2200BFFF);
    public static readonly SKColor Glow         = new(0x4400FF88);
    public static readonly SKColor Warning      = new(0xFFFFAA00);

    public static SKFont MonoFont(float size)
    {
        var typeface = SKTypeface.FromFamilyName("Consolas", SKFontStyle.Normal)
            ?? SKTypeface.FromFamilyName("Courier New", SKFontStyle.Normal)
            ?? SKTypeface.Default;

        return new SKFont(typeface, size);
    }

    public static SKPaint LinePaint(SKColor color, float strokeWidth = 1.5f) => new()
    {
        Color = color,
        StrokeWidth = strokeWidth,
        IsAntialias = true,
        Style = SKPaintStyle.Stroke,
    };

    public static SKPaint FillPaint(SKColor color) => new()
    {
        Color = color,
        IsAntialias = true,
        Style = SKPaintStyle.Fill,
    };

    public static SKPaint GlowPaint(SKColor color, float sigma = 6f) => new()
    {
        Color = color,
        StrokeWidth = 2f,
        IsAntialias = true,
        Style = SKPaintStyle.Stroke,
        MaskFilter = SKMaskFilter.CreateBlur(SKBlurStyle.Normal, sigma),
    };

    public static SKPaint TextPaint(SKColor color, float size) => new()
    {
        Color = color,
        IsAntialias = true,
    };
}
