using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using PMAC.DAL;
using System.Data.SqlClient;


namespace PMAC.DAL
{
    public class ComplexDataRepository:IDisposable, IComplexDataRepository
    {
        private bool disposedValue = false;
        private DBEntities context = new DBEntities();

        public IEnumerable<t_Data_Complexes> GetComplexData(string loggerID, DateTime startDate, DateTime endDate)
        {
            return context.t_Data_Complexes.Where(d => d.LoggerId == loggerID && d.TimeStamp >= startDate && d.TimeStamp <= endDate);
        }

        public IEnumerable<HourlyData> GetHourlyData(string siteId, DateTime startDate, DateTime endDate)
        {
            return context.Database.SqlQuery<HourlyData>("exec p_HourlyData_Select @SiteId,@StartDate,@EndDate", new SqlParameter("SiteId", siteId), new SqlParameter("StartDate", startDate), new SqlParameter("EndDate", endDate)).ToList();
        }

        public IEnumerable<ComplexData> GetCustomComplexData()
        {
            return context.Database.SqlQuery<ComplexData>("exec p_ComplexData_Select_Faster").ToList();
        }

        public IEnumerable<ComplexData> GetCustomComplexDataForStaff(string staffId)
        {
            return context.Database.SqlQuery<ComplexData>("exec p_ComplexData_Select_For_Staff @StaffId", new SqlParameter("StaffId", staffId)).ToList();
        }

        public IEnumerable<ComplexData> GetCustomComplexDataForConsumer(string consumerId)
        {
            return context.Database.SqlQuery<ComplexData>("exec p_ComplexData_Select_For_Consumer @ConsumerId", new SqlParameter("ConsumerId", consumerId)).ToList();
        }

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
}