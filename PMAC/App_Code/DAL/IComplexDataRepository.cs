using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;


namespace PMAC.DAL
{
    public interface IComplexDataRepository : IDisposable
    {
        IEnumerable<t_Data_Complexes> GetComplexData(string loggerID, DateTime startDate, DateTime endDate);

        IEnumerable<HourlyData> GetHourlyData(string siteId, DateTime startDate, DateTime endDate);

        IEnumerable<ComplexData> GetCustomComplexData();

        IEnumerable<ComplexData> GetCustomComplexDataForStaff(string staffId);

        IEnumerable<ComplexData> GetCustomComplexDataForConsumer(string consumerId);
    }
}