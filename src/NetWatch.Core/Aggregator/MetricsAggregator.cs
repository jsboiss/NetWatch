using NetWatch.Core.Collections;
using NetWatch.Core.Interfaces;
using NetWatch.Core.Models;

namespace NetWatch.Core.Aggregator;

public sealed class MetricsAggregator(INetworkMetricsProvider provider, int historyLength = 300) : IDisposable
{
    private INetworkMetricsProvider Provider { get; } = provider;
    private RingBuffer<float> ReceiveHistory { get; } = new RingBuffer<float>(historyLength);
    private RingBuffer<float> SendHistory { get; } = new RingBuffer<float>(historyLength);
    private int HistoryLength { get; } = historyLength;

    private float PeakReceive { get; set; }
    private float PeakSend { get; set; }
    private long SessionReceived { get; set; }
    private long SessionSent { get; set; }

    private DateTimeOffset LastPollTime { get; set; } = DateTimeOffset.Now;
    private double LastPollInterval { get; set; } = 0.1;

    private volatile DashboardState current = DashboardState.Empty(historyLength);

    public DashboardState Current => current;

    public void Poll()
    {
        var now = DateTimeOffset.Now;
        LastPollInterval = Math.Clamp((now - LastPollTime).TotalSeconds, 0.01, 2.0);
        LastPollTime = now;

        var adapters = Provider.Poll();

        float totalReceive = 0;
        float totalSend = 0;
        long totalBytesReceived = 0;
        long totalBytesSent = 0;

        foreach (var adapter in adapters)
        {
            totalReceive += adapter.BytesReceivedPerSec;
            totalSend += adapter.BytesSentPerSec;
            totalBytesReceived += adapter.TotalBytesReceived;
            totalBytesSent += adapter.TotalBytesSent;
        }

        ReceiveHistory.Write(totalReceive);
        SendHistory.Write(totalSend);

        if (totalReceive > PeakReceive)
        {
            PeakReceive = totalReceive;
        }

        if (totalSend > PeakSend)
        {
            PeakSend = totalSend;
        }

        SessionReceived = totalBytesReceived;
        SessionSent = totalBytesSent;

        var rxHistory = new float[HistoryLength];
        var txHistory = new float[HistoryLength];
        ReceiveHistory.CopyTo(rxHistory);
        SendHistory.CopyTo(txHistory);

        current = new DashboardState(
            Adapters: adapters,
            ReceiveHistory: rxHistory,
            SendHistory: txHistory,
            PeakReceivePerSec: PeakReceive,
            PeakSendPerSec: PeakSend,
            SessionBytesReceived: SessionReceived,
            SessionBytesSent: SessionSent,
            Timestamp: now,
            PollIntervalSeconds: LastPollInterval
        );
    }

    public void Dispose() => Provider.Dispose();
}
