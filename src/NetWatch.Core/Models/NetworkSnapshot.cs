namespace NetWatch.Core.Models;

public sealed record NetworkSnapshot(
    string AdapterName,
    float BytesReceivedPerSec,
    float BytesSentPerSec,
    long TotalBytesReceived,
    long TotalBytesSent,
    DateTimeOffset Timestamp
);
