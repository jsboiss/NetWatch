using System.Net.NetworkInformation;
using NetWatch.Core.Interfaces;
using NetWatch.Core.Models;

namespace NetWatch.Platform;

public sealed class NetworkMetricsProvider : INetworkMetricsProvider
{
    private Dictionary<string, AdapterState> State { get; } = [];

    public IReadOnlyList<NetworkSnapshot> Poll()
    {
        var interfaces = NetworkInterface.GetAllNetworkInterfaces();
        var snapshots = new List<NetworkSnapshot>(interfaces.Length);
        var now = DateTime.UtcNow;

        foreach (var i in interfaces)
        {
            if (i.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
            if (i.OperationalStatus != OperationalStatus.Up) continue; 

            IPv4InterfaceStatistics stats;
            try 
            { 
                stats = i.GetIPv4Statistics(); 
            }
            catch 
            { 
                continue; 
            }

            long rx = stats.BytesReceived;
            long tx = stats.BytesSent;

            if (!State.TryGetValue(i.Id, out var state))
            {
                state = new AdapterState(i.Name) 
                { 
                    PrevRx = rx, 
                    PrevTx = tx, 
                    PrevTime = now 
                };

                State[i.Id] = state;
                continue; // need two readings to compute a rate
            }

            double elapsed = (now - state.PrevTime).TotalSeconds;
            if (elapsed < 0.01)
            {
                continue; 
            }

            float rxRate = (float)((rx - state.PrevRx) / elapsed);
            float txRate = (float)((tx - state.PrevTx) / elapsed);

            // clamp negatives (counter reset on adapter reconnect)
            if (rxRate < 0) rxRate = 0;
            if (txRate < 0) txRate = 0;

            state.TotalRx += Math.Max(0, rx - state.PrevRx);
            state.TotalTx += Math.Max(0, tx - state.PrevTx);
            state.PrevRx = rx;
            state.PrevTx = tx;
            state.PrevTime = now;

            snapshots.Add(new NetworkSnapshot(
                AdapterName: i.Name,
                BytesReceivedPerSec: rxRate,
                BytesSentPerSec: txRate,
                TotalBytesReceived: state.TotalRx,
                TotalBytesSent: state.TotalTx,
                Timestamp: DateTimeOffset.Now
            ));
        }

        return snapshots;
    }

    public void Dispose() { }

    private sealed class AdapterState(string name)
    {
        public string Name { get; } = name;
        public long PrevRx { get; set; }
        public long PrevTx { get; set; }
        public DateTime PrevTime { get; set; } = DateTime.UtcNow;
        public long TotalRx { get; set; }
        public long TotalTx { get; set; }
    }
}
