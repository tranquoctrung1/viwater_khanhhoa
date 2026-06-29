using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;
using Microsoft.AspNet.SignalR;
using PMAC.Realtime;

/// <summary>
/// Polls dbo.t_Channel_Configurations every 10 seconds via CHECKSUM_AGG.
/// When any LastValue or TimeStamp changes, pushes onDataChanged() to all
/// connected SignalR map clients via MapHub.
/// Replaces SqlDependency which requires complex Service Broker configuration.
/// </summary>
public static class MapSqlDependencyService
{
    private static readonly string ConnStr =
        ConfigurationManager.ConnectionStrings["DBConnectionString"].ConnectionString;

    private static Timer _timer;
    private static int _lastChecksum = 0;
    private static bool _initialized = false;

    public static void Start()
    {
        // Capture baseline checksum immediately so first tick doesn't push spuriously.
        try
        {
            _lastChecksum = GetChecksum();
            _initialized = true;
            WriteLog(string.Format("Start() OK. Baseline checksum={0}", _lastChecksum));
        }
        catch (Exception ex)
        {
            WriteLog("Start() baseline checksum failed: " + ex.Message);
        }

        // Poll every 10 seconds.
        _timer = new Timer(OnTick, null, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(5));
    }

    public static void Stop()
    {
        try
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
            WriteLog("Stop() OK.");
        }
        catch { }
    }

    private static void OnTick(object state)
    {
        if (!_initialized) return;
        try
        {
            int current = GetChecksum();
            if (current != _lastChecksum)
            {
                WriteLog(string.Format("Change detected: {0} → {1}. Pushing onDataChanged.", _lastChecksum, current));
                _lastChecksum = current;
                try
                {
                    var hub = GlobalHost.ConnectionManager.GetHubContext<MapHub>();
                    hub.Clients.All.onDataChanged();
                    WriteLog("Pushed onDataChanged to all clients.");
                }
                catch (Exception ex)
                {
                    WriteLog("Hub push failed: " + ex.Message);
                }
            }
        }
        catch (Exception ex)
        {
            WriteLog("OnTick error: " + ex.Message);
        }
    }

    private static int GetChecksum()
    {
        using (var conn = new SqlConnection(ConnStr))
        using (var cmd = new SqlCommand(
            "SELECT CHECKSUM_AGG(CAST(CHECKSUM([LastValue],[TimeStamp],[LastIndex]) AS INT)) " +
            "FROM [dbo].[t_Channel_Configurations]",
            conn))
        {
            conn.Open();
            object result = cmd.ExecuteScalar();
            return (result == null || result == DBNull.Value) ? 0 : (int)result;
        }
    }

    private static void WriteLog(string msg)
    {
        try
        {
            string path = System.Web.HttpRuntime.AppDomainAppPath + "MapDep.log";
            string line = DateTime.Now.ToString("HH:mm:ss") + " " + msg + "\r\n";
            System.IO.File.AppendAllText(path, line);
        }
        catch { }
        System.Diagnostics.Debug.WriteLine("[MapDep] " + msg);
    }
}
