using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;


namespace PMAC.DAL
{
    public interface ILoggerDataRepository : IDisposable
    {
        List<t_Data_Logger> GetLoggerData(string channelID, DateTime startDate, DateTime endDate);
        List<t_Data_Logger> GetLoggerData2(string channelID, DateTime startDate, DateTime endDate, string nhap);

        List<t_Data_Logger> GetLoggerIndexes(string channelID, DateTime startDate, DateTime endDate);

        t_Data_Logger GetLoggerIndex(string channelID, DateTime timeStamp);
    }
}