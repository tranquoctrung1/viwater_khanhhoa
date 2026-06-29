using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PlantReportRepository
/// </summary>
public class PlantReportRepository: IDisposable, IPlantReportRepository
{
    private bool disposedValue = false;
    private DBEntities context = new DBEntities();

    public IEnumerable<PlantReportViewModel> GetHourlyData(DateTime start, DateTime end)
    {
        return context.Database.SqlQuery<PlantReportViewModel>("exec [p_PlantHourlyReport] @Start ,@End", new SqlParameter("Start", start), new SqlParameter("End", end)).ToList();
    }

    public IEnumerable<PlantReportViewModel> GetDailyData(DateTime start, DateTime end)
    {
        return context.Database.SqlQuery<PlantReportViewModel>("exec [p_PlantDailyReport] @Start ,@End", new SqlParameter("Start", start), new SqlParameter("End", end)).ToList();
    }

    public IEnumerable<PlantReportViewModel> GetMonthlyData(DateTime start, DateTime end)
    {
        return context.Database.SqlQuery<PlantReportViewModel>("exec [p_PlantMonthlyReport] @Start ,@End", new SqlParameter("Start", start), new SqlParameter("End", end)).ToList();
    }

    //public IEnumerable<vw_PlantScheduleParams> GetScheduleParams()
    //{
    //    return context.vw_PlantScheduleParams.ToList();
    //}

    //public IEnumerable<vw_PlantCmdParams> GetCmdParams()
    //{
    //    return context.vw_PlantCmdParams.ToList();
    //}

    protected void Dispose(bool isDisposing)
    {
        if (!this.disposedValue)
        {
            if (isDisposing)
            {
                context.Dispose();
            }
        }
        disposedValue = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}