namespace NetWatch.Core.Models;

public sealed record DashboardState(
    IReadOnlyList<NetworkSnapshot> Adapters,
    float[] ReceiveHistory,
    float[] SendHistory,
    float PeakReceivePerSec,
    float PeakSendPerSec,
    long SessionBytesReceived,
    long SessionBytesSent,
    DateTimeOffset Timestamp,
    double PollIntervalSeconds
)
{
    public static DashboardState Empty(int historyLength) => new(
        Adapters: [],
        ReceiveHistory: new float[historyLength],
        SendHistory: new float[historyLength],
        PeakReceivePerSec: 0,
        PeakSendPerSec: 0,
        SessionBytesReceived: 0,
        SessionBytesSent: 0,
        Timestamp: DateTimeOffset.Now,
        PollIntervalSeconds: 0.1
    );
}
