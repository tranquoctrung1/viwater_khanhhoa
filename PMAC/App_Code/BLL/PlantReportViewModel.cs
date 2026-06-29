using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PlantHourlyReportViewModel
/// </summary>
public class PlantReportViewModel
{
    public int PlantId { get; set; }
    public DateTime TimeStamp { get; set; }
    public double? Value { get; set; }
    public string Plant { get; set; }
    public Nullable<double> cmdHour { get; set; }
    public Nullable<double> cmdDay { get; set; }
    public Nullable<double> cmdMonth { get; set; }
    public Nullable<double> schHour { get; set; }
    public Nullable<double> schDay { get; set; }
    public Nullable<double> schMonth { get; set; }
}