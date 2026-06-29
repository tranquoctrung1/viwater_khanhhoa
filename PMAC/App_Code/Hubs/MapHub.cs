using Microsoft.AspNet.SignalR;

namespace PMAC.Realtime
{
    /// <summary>
    /// SignalR hub powering the real-time map. Clients call RequestMapData to
    /// pull the current site + channel payload; the server pushes onDataChanged
    /// notifications (from MapSqlDependencyService) when telemetry changes.
    /// </summary>
    public class MapHub : Hub
    {
        // Client calls this to request the current data (on connect and after onDataChanged).
        public void RequestMapData(string username)
        {
            var data = MapDataService.GetMapData(username);
            Clients.Caller.receiveMapData(data);
        }
    }
}
