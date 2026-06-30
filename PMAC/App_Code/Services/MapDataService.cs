using System.Collections.Generic;
using System.Linq;
using PMAC.BLL;
using PMAC.DAL;

/// <summary>
/// Centralizes map data fetching so it can be reused by the SignalR hub
/// (per-user pull) and the SqlDependency listener (change notifications).
/// </summary>
public class MapDataService
{
    // Returns the combined payload: sites + their channels (keyed by SiteId).
    public static MapPayload GetMapData(string username)
    {
        var siteBL = new SiteBL();
        var channelBL = new ChannelConfigurationBL();

        // Role-filtered list of sites for this user.
        List<t_Sites> sites = GetSitesForUser(siteBL, username);

        var payload = new MapPayload
        {
            Sites = sites
                .OrderBy(s => s.DisplayGroup)
                .ThenBy(s => s.SiteAliasName)
                .Select(s => new MSiteData
                {
                    SiteId = s.SiteId,
                    SiteAliasName = s.SiteAliasName,
                    Location = s.Location,
                    Latitude = s.Latitude ?? 0,
                    Longitude = s.Longitude ?? 0,
                    LoggerId = s.LoggerId,
                    LabelAnchorX = s.LabelAnchorX,
                    LabelAnchorY = s.LabelAnchorY,
                    DisplayGroup = s.DisplayGroup
                })
                .ToList(),
            Channels = new Dictionary<string, List<MChannelData>>()
        };

        foreach (var site in sites.Where(s => !string.IsNullOrEmpty(s.LoggerId)))
        {
            int delayMin = site.SetDelayTime ?? 60;
            var channels = channelBL.GetChannelConfigurationsByLoggerID(site.LoggerId)
                .OrderBy(c => c.ChannelName)
                .Select(c => new MChannelData
                {
                    ChannelId = c.ChannelId,
                    ChannelName = c.ChannelName,
                    Unit = c.Unit,
                    LastValue = c.LastValue.HasValue ? c.LastValue.Value.ToString("0.00") : "NO DATA",
                    LastIndex = c.LastIndex.HasValue ? c.LastIndex.Value.ToString("0,0") : "",
                    TimeStamp = c.TimeStamp.HasValue ? c.TimeStamp.Value.ToString("dd/MM/yyyy HH:mm") : "NO DATA",
                    DisplayOnLabel = c.DisplayOnLabel ?? false,
                    Press1 = c.Pressure1 ?? false,
                    Press2 = c.Pressure2 ?? false,
                    Status = ComputeStatus(c, delayMin)
                })
                .ToList();

            payload.Channels[site.SiteId] = channels;
        }

        return payload;
    }

    private static int ComputeStatus(t_Channel_Configurations c, int delayMin)
    {
        if (c.Pressure1 != true && c.Pressure2 != true) return 0;
        int status = 1;
        if (c.TimeStamp.HasValue && (System.DateTime.Now - c.TimeStamp.Value).TotalMinutes >= delayMin)
            status = 2;
        if (!c.LastValue.HasValue || c.LastValue.Value <= 0)
            status = 4;
        return status;
    }

    private static List<t_Sites> GetSitesForUser(SiteBL siteBL, string username)
    {
        if (string.IsNullOrEmpty(username))
            return siteBL.GetSitesForMap().ToList();

        var userBL = new UserBL();
        var user = userBL.GetUser(username);
        if (user == null)
            return siteBL.GetSitesForMap().ToList();

        if (user.Role == "consumer")
            return siteBL.GetSitesForMapByConsumerID(user.ConsumerId).ToList();
        if (user.Role == "staff")
            return siteBL.GetSitesForMapByStaffId(user.StaffId).ToList();

        return siteBL.GetSitesForMap().ToList();
    }
}

public class MapPayload
{
    public List<MSiteData> Sites { get; set; }
    public Dictionary<string, List<MChannelData>> Channels { get; set; }
}

public class MSiteData
{
    public string SiteId { get; set; }
    public string SiteAliasName { get; set; }
    public string Location { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string LoggerId { get; set; }
    public int? LabelAnchorX { get; set; }
    public int? LabelAnchorY { get; set; }
    public string DisplayGroup { get; set; }
}

public class MChannelData
{
    public string ChannelId { get; set; }
    public string ChannelName { get; set; }
    public string Unit { get; set; }
    public string LastValue { get; set; }
    public string LastIndex { get; set; }
    public string TimeStamp { get; set; }
    public bool DisplayOnLabel { get; set; }
    public bool Press1 { get; set; }
    public bool Press2 { get; set; }
    public int Status { get; set; }
}
