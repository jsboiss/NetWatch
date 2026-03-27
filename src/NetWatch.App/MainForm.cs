using SkiaSharp.Views.Desktop;
using NetWatch.Core.Aggregator;
using NetWatch.Platform;
using NetWatch.Rendering;

namespace NetWatch.App;

public sealed class MainForm : Form
{
    private MetricsAggregator Aggregator { get; }
    private DashboardRenderer Renderer { get; } = new();
    private SKControl SkControl { get; }
    private System.Windows.Forms.Timer RenderTimer { get;}
    private System.Windows.Forms.Timer DataTimer { get; }

    public MainForm()
    {
        Text = "NetWatch";
        Size = new Size(1000, 420);
        MinimumSize = new Size(700, 300);
        BackColor = Color.Black;
        FormBorderStyle = FormBorderStyle.Sizable;

        SkControl = new SKControl { Dock = DockStyle.Fill };
        SkControl.PaintSurface += OnPaintSurface;
        Controls.Add(SkControl);

        Aggregator = new MetricsAggregator(new NetworkMetricsProvider(), historyLength: 300);

        // Data poll at 100ms — using NetworkInterface deltas so we own the rate calculation
        DataTimer = new System.Windows.Forms.Timer { Interval = 100 };
        DataTimer.Tick += (_, _) => Aggregator.Poll();
        DataTimer.Start();

        // Render at ~60fps
        RenderTimer = new System.Windows.Forms.Timer { Interval = 16 };
        RenderTimer.Tick += (_, _) => SkControl.Invalidate();
        RenderTimer.Start();

        // Initial poll so we don't start blank
        Aggregator.Poll();
    }

    private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
    {
        Renderer.Draw(e.Surface.Canvas, e.Info.Width, e.Info.Height, Aggregator.Current);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        RenderTimer.Stop();
        DataTimer.Stop();
        Aggregator.Dispose();
        base.OnFormClosed(e);
    }
}
