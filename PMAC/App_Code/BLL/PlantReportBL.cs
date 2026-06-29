using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PlantReportBL
/// </summary>
/// 
namespace PMAC.BLL
{
    [DataObject]
    public class PlantReportBL : IDisposable
    {
        private IPlantReportRepository plantReportRepository;
        private bool disposedValue = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposedValue)
            {
                if (disposing)
                {
                    plantReportRepository.Dispose();
                }
            }
            this.disposedValue = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public PlantReportBL()
        {
            plantReportRepository = new PlantReportRepository();
        }

        public PlantReportBL(IPlantReportRepository plantReportRepository)
        {
            this.plantReportRepository = plantReportRepository;
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<PlantReportViewModel> GetHourlyData(DateTime start, DateTime end)
        {
            return plantReportRepository.GetHourlyData(start, end);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<PlantReportViewModel> GetDailyData(DateTime start, DateTime end)
        {
            return plantReportRepository.GetDailyData(start, end);
        }

        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public IEnumerable<PlantReportViewModel> GetMonthlyData(DateTime start, DateTime end)
        {
            return plantReportRepository.GetMonthlyData(start, end);
        }

        //[DataObjectMethod(DataObjectMethodType.Select, true)]
        //public IEnumerable<vw_PlantScheduleParams> GetScheduleParams()
        //{
        //    return plantReportRepository.GetScheduleParams();
        //}

        //[DataObjectMethod(DataObjectMethodType.Select, true)]
        //public IEnumerable<vw_PlantCmdParams> GetCmdParams()
        //{
        //    return plantReportRepository.GetCmdParams();
        //}
    }
}