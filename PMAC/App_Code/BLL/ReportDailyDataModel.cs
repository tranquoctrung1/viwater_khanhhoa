using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ReportDailyDataModel
/// </summary>
public class ReportDailyDataModel
{
    public string SiteId { get; set; }

    public DateTime TimeStamp { get; set; }

    public double? Value { get; set; }

    public string Location { get; set; }

    public string Marks { get; set; }

    public int Size { get; set; }

    public bool NotEnoughData { get; set; }

    public string inout { get; set; }
}