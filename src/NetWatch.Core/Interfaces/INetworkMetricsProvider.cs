using NetWatch.Core.Models;

namespace NetWatch.Core.Interfaces;

public interface INetworkMetricsProvider : IDisposable
{
    IReadOnlyList<NetworkSnapshot> Poll();
}
