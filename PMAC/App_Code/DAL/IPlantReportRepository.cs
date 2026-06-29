using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for IPlantReportRepository
/// </summary>
public interface IPlantReportRepository: IDisposable
{
    IEnumerable<PlantReportViewModel> GetHourlyData(DateTime start, DateTime end);
    IEnumerable<PlantReportViewModel> GetDailyData(DateTime start, DateTime end);
    IEnumerable<PlantReportViewModel> GetMonthlyData(DateTime start, DateTime end);

    //IEnumerable<vw_PlantScheduleParams> GetScheduleParams();
    //IEnumerable<vw_PlantCmdParams> GetCmdParams();
}