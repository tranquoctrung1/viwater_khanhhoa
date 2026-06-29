using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using PMAC.DAL;
using PMAC.BLL;
using System.Globalization;

namespace PMAC.BLL
{
    /// <summary>
    /// Summary description for LoggerDataHelper
    /// </summary>
    /// 
    public class LoggerDataHelper
    {
        
        SiteBL _siteBL = new SiteBL();
       
        LoggerDataBL _loggerDataBL = new LoggerDataBL();
        ChannelConfigurationBL _channelConfigurationBL = new ChannelConfigurationBL();
LoggerConfigurationBL _loggerConfigurationBL = new LoggerConfigurationBL();
 public IList<LoggerDataViewModel> GetComplexLoggerData2(string loggerID, DateTime startDate, DateTime endDate)
        {
            List<LoggerDataViewModel> listLoggerDataViewModel = new List<LoggerDataViewModel>();
            // var site = _siteBL.GetSite(siteID);
            var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
            var site = _siteBL.GetSite(loggerConfiguration.SiteId);
            double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
            double startDay = Convert.ToDouble(site.StartDay);
            if (site.LoggerId.Contains("__"))//inventia
            {
                //startDate = startDate.AddHours(startHour).AddSeconds(1).AddSeconds(1);
                startDate = startDate.AddDays(startDay - 1).AddHours(startHour);
                //endDate = endDate.AddDays(1).AddHours(startHour).AddSeconds(1);
                endDate = startDate;
            }
            else
            {
                // startDate = startDate.AddHours(startHour).AddSeconds(1);
                //endDate = endDate.AddDays(1).AddHours(startHour);
                startDate = startDate.AddDays(startDay - 1).AddHours(startHour);
                endDate = startDate;
            }
            List<t_Data_Logger> listForward = new List<t_Data_Logger>();
            List<t_Data_Logger> listReverse = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure1 = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure2 = new List<t_Data_Logger>();
            List<t_Data_Logger> listForwardIndex = new List<t_Data_Logger>();
            List<t_Data_Logger> listReverseIndex = new List<t_Data_Logger>();
            try
            {
                if (loggerConfiguration.ForwardFlow != null)
                {
                    string channelForward = "";
                    //string channelForward = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ForwardFlow);
                    channelForward = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "f").ChannelId;

                    listForward = _loggerDataBL.GetLoggerData(channelForward, startDate, endDate);
                    listForwardIndex = _loggerDataBL.GetLoggerIndexes(channelForward, startDate, endDate);
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }

            try
            {
                if (loggerConfiguration.ReverseFlow != null)
                {
                    string channelReverse = "";

                    //string channelReverse = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ReverseFlow);
                    channelReverse = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "r").ChannelId;

                    listReverse = _loggerDataBL.GetLoggerData(channelReverse, startDate, endDate);
                    listReverseIndex = _loggerDataBL.GetLoggerIndexes(channelReverse, startDate, endDate);
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }

            try
            {
                if (loggerConfiguration.Pressure1 != null)
                {
                    string channelPressure1 = "";
                    //string channelPressure1 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure1);
                    channelPressure1 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p1").ChannelId;

                    listPressure1 = _loggerDataBL.GetLoggerData(channelPressure1, startDate, endDate);
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }

            try
            {
                if (loggerConfiguration.Pressure2 != null)
                {
                    string channelPressure2 = "";
                    //string channelPressure2 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure2);
                    channelPressure2 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p2").ChannelId;

                    listPressure2 = _loggerDataBL.GetLoggerData(channelPressure2, startDate, endDate);
                }
            }
            catch (Exception ex)
            {
                //throw ex;
            }

            List<t_Data_Logger> temp = new List<t_Data_Logger>();
            if (listForward.Count != 0)
            {
                temp = listForward;
                goto t;
            }
            if (listReverse.Count != 0)
            {
                temp = listReverse;
                goto t;
            }
            if (listPressure1.Count != 0)
            {
                temp = listPressure1;
                goto t;
            }
            if (listPressure2.Count != 0)
            {
                temp = listPressure2;
            }
        t:
            if (listForward.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listForward.Add(t);
                }
            }
            if (listReverse.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listReverse.Add(t);
                }
            }
            if (listPressure1.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure1.Add(t);
                }
            }
            if (listPressure2.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure2.Add(t);
                }
            }
            if (listForwardIndex.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listForwardIndex.Add(t);
                }
            }
            if (listReverseIndex.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listReverseIndex.Add(t);
                }
            }
            //double interval = temp[1].TimeStamp.Subtract(temp[0].TimeStamp).TotalMinutes;
            //double mul = interval / 60;
            for (int i = 0; i < temp.Count; i++)
            {
                LoggerDataViewModel loggerDataViewModel = new LoggerDataViewModel();
                loggerDataViewModel.ForwardIndex = listForwardIndex[i].Value ?? 0;
                loggerDataViewModel.NetIndex = (listForwardIndex[i].Value ?? 0) - (listReverseIndex[i].Value ?? 0);
                loggerDataViewModel.FlowRate = (listForward[i].Value) ?? 0 - (listReverse[i].Value ?? 0);
                loggerDataViewModel.Pressure = (listPressure2[i].Value) ?? (listPressure1[i].Value ?? 0);
                loggerDataViewModel.ReverseIndex = listReverseIndex[i].Value ?? 0;
                loggerDataViewModel.TimeStamp = temp[i].TimeStamp;
                listLoggerDataViewModel.Add(loggerDataViewModel);
            }
            return listLoggerDataViewModel;
        }
        public List<LoggerDataViewModel2> GetAllComplexLoggerData(DateTime startDate, DateTime endDate)
        {
            CultureInfo cul = new CultureInfo("en-GB");
            List<LoggerDataViewModel2> list = new List<LoggerDataViewModel2>();
            var sites = _siteBL.GetSites();
            foreach (t_Sites site in sites)
            {
                var channels = _channelConfigurationBL.GetChannelConfigurationsByLoggerID(site.LoggerId);
                foreach (t_Channel_Configurations channel in channels)
                {
                    var data = _loggerDataBL.GetLoggerData(channel.ChannelId,  startDate, endDate);
                
                    //int tempstime = startDate.Hour -1;
                   // int tempstime = startDate.Minute - 30;
                    foreach (var dt in data)
                    {
                      
                     
                      
                            LoggerDataViewModel2 r = new LoggerDataViewModel2();
                            r.ChannelDescription = channel.ChannelName;
                            r.SiteAliasName = site.SiteAliasName;
                            r.TimeStamp = DateTime.Parse(dt.TimeStamp.ToString("yyyy-MM-dd HH:mm", cul));

                            r.Unit = channel.Unit;
                            r.Value = dt.Value;
                            list.Add(r);
                     
                       
                    }
                }

            }
            return list;
        }
        public List<LoggerDataViewModel2> GetAllComplexLoggerData2(string nhap, DateTime startDate, DateTime endDate)
        {
            CultureInfo cul = new CultureInfo("en-GB");
            List<LoggerDataViewModel2> list = new List<LoggerDataViewModel2>();
            var sites = _siteBL.GetSites();
           
            foreach (t_Sites site in sites)
            {
                var channels = _channelConfigurationBL.GetChannelConfigurationsByLoggerID(site.LoggerId);
                foreach (t_Channel_Configurations channel in channels)
                {
                    var data = _loggerDataBL.GetLoggerData2(channel.ChannelId, startDate, endDate,nhap);
                    
                       foreach (var dt in data)
                       {
                               LoggerDataViewModel2 r = new LoggerDataViewModel2();
                               r.ChannelDescription = channel.ChannelName;
                               r.SiteAliasName = site.SiteAliasName;
                               r.TimeStamp = DateTime.Parse(dt.TimeStamp.ToString("yyyy-MM-dd HH:mm", cul));

                               r.Unit = channel.Unit;
                               r.Value = dt.Value;
                               list.Add(r);
                              
                       }
               
                }

            }
            return list;
        }

        //public IList<LoggerDataViewModel1> GetAllComplexLoggerData(DateTime startDate, DateTime endDate)
        //{
        //    CultureInfo cul = new CultureInfo("en-GB");
        //    var lstSite = _siteBL.GetSites();
        //    List<LoggerDataViewModel1> lst = new List<LoggerDataViewModel1>(); 
        //    foreach (var s in lstSite)
        //    {
        //        List<LoggerDataViewModel1> listLoggerDataViewModel = new List<LoggerDataViewModel1>();
        //        var site = _siteBL.GetSite(s.SiteId);
        //        var loggerConfiguration = site.t_Logger_Configurations;
        //        double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
        //        if (site.LoggerId.Contains("__"))//inventia
        //        {
        //            startDate = startDate.AddHours(startHour).AddSeconds(1).AddSeconds(1);
        //            endDate = endDate.AddDays(1).AddHours(startHour).AddSeconds(1);
        //        }
        //        else
        //        {
        //            startDate = startDate.AddHours(startHour).AddSeconds(1);
        //            endDate = endDate.AddDays(1).AddHours(startHour);
        //        }
        //        List<t_Data_Logger> listForward = new List<t_Data_Logger>();
        //        List<t_Data_Logger> listReverse = new List<t_Data_Logger>();
        //        List<t_Data_Logger> listPressure1 = new List<t_Data_Logger>();
        //        List<t_Data_Logger> listPressure2 = new List<t_Data_Logger>();
        //        List<t_Data_Logger> listForwardIndex = new List<t_Data_Logger>();
        //        List<t_Data_Logger> listReverseIndex = new List<t_Data_Logger>();
        //        try
        //        {
        //            if (loggerConfiguration.ForwardFlow != null)
        //            {
        //                string channelForward = "";
        //                //string channelForward = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ForwardFlow);
        //                channelForward = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "f").ChannelId;

        //                listForward = _loggerDataBL.GetLoggerData(channelForward, startDate, endDate);
        //                listForwardIndex = _loggerDataBL.GetLoggerIndexes(channelForward, startDate, endDate);
        //            }
        //        }
        //        catch(Exception e1)
        //        {
        //        }
        //        try
        //        {
        //            if (loggerConfiguration.ReverseFlow != null)
        //            {
        //                string channelReverse = "";
        //                //string channelReverse = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ReverseFlow);
        //                channelReverse = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "r").ChannelId;

        //                listReverse = _loggerDataBL.GetLoggerData(channelReverse, startDate, endDate);
        //                listReverseIndex = _loggerDataBL.GetLoggerIndexes(channelReverse, startDate, endDate);
        //            }
        //        }
        //        catch (Exception e2)
        //        {
        //        }
        //        try
        //        {
        //            if (loggerConfiguration.Pressure1 != null)
        //            {
        //                string channelPressure1 = "";
        //                //string channelPressure1 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure1);
        //                channelPressure1 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p1").ChannelId;

        //                listPressure1 = _loggerDataBL.GetLoggerData(channelPressure1, startDate, endDate);
        //            }
        //        }
        //        catch (Exception e3)
        //        {
        //        }
        //        try
        //        {

        //            if (loggerConfiguration.Pressure2 != null)
        //            {
        //                string channelPressure2 = "";
        //                //string channelPressure2 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure2);
        //                channelPressure2 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p2").ChannelId;

        //                listPressure2 = _loggerDataBL.GetLoggerData(channelPressure2, startDate, endDate);
        //            }
        //        }
        //        catch (Exception e4)
        //        {
        //        }
        //        List<t_Data_Logger> temp = new List<t_Data_Logger>();
        //        if (listForward.Count != 0)
        //        {
        //            temp = listForward;
        //            goto t;
        //        }
        //        if (listReverse.Count != 0)
        //        {
        //            temp = listReverse;
        //            goto t;
        //        }
        //        if (listPressure1.Count != 0)
        //        {
        //            temp = listPressure1;
        //            goto t;
        //        }
        //        if (listPressure2.Count != 0)
        //        {
        //            temp = listPressure2;
        //        }
        //    t:
        //        if (listForward.Count == 0)
        //        {
        //            foreach (var item in temp)
        //            {
        //                t_Data_Logger t = new t_Data_Logger();
        //                t.TimeStamp = item.TimeStamp;
        //                listForward.Add(t);
        //            }
        //        }
        //        if (listReverse.Count == 0)
        //        {
        //            foreach (var item in temp)
        //            {
        //                t_Data_Logger t = new t_Data_Logger();
        //                t.TimeStamp = item.TimeStamp;
        //                listReverse.Add(t);
        //            }
        //        }
        //        if (listPressure1.Count == 0)
        //        {
        //            foreach (var item in temp)
        //            {
        //                t_Data_Logger t = new t_Data_Logger();
        //                t.TimeStamp = item.TimeStamp;
        //                listPressure1.Add(t);
        //            }
        //        }
        //        if (listPressure2.Count == 0)
        //        {
        //            foreach (var item in temp)
        //            {
        //                t_Data_Logger t = new t_Data_Logger();
        //                t.TimeStamp = item.TimeStamp;
        //                listPressure2.Add(t);
        //            }
        //        }
        //        if (listForwardIndex.Count == 0)
        //        {
        //            foreach (var item in temp)
        //            {
        //                t_Data_Logger t = new t_Data_Logger();
        //                t.TimeStamp = item.TimeStamp;
        //                listForwardIndex.Add(t);
        //            }
        //        }
        //        if (listReverseIndex.Count == 0)
        //        {
        //            foreach (var item in temp)
        //            {
        //                t_Data_Logger t = new t_Data_Logger();
        //                t.TimeStamp = item.TimeStamp;
        //                listReverseIndex.Add(t);
        //            }
        //        }
        //        //double interval = temp[1].TimeStamp.Subtract(temp[0].TimeStamp).TotalMinutes;
        //        //double mul = interval / 60;
        //        for (int i = 0; i < temp.Count; i++)
        //        {
        //            LoggerDataViewModel1 loggerDataViewModel = new LoggerDataViewModel1();
        //            loggerDataViewModel.ForwardIndex = listForwardIndex[i].Value ?? 0;
        //            loggerDataViewModel.NetIndex = listForwardIndex[i].Value ?? 0 - listReverseIndex[i].Value ?? 0;
        //            loggerDataViewModel.FlowRate = listForward[i].Value ?? 0 - listReverse[i].Value ?? 0;
        //            loggerDataViewModel.ForwardFlow = listForward[i].Value ?? 0;
        //            loggerDataViewModel.ReverseFlow = listReverse[i].Value ?? 0;
        //            loggerDataViewModel.FlowRate = listForward[i].Value ?? 0 - listReverse[i].Value ?? 0;
        //            loggerDataViewModel.Pressure1 = listPressure1[i].Value?? 0;
        //            loggerDataViewModel.Pressure2 = listPressure2[i].Value ??0;
        //            loggerDataViewModel.ReverseIndex = listReverseIndex[i].Value ?? 0;
        //            loggerDataViewModel.TimeStamp = DateTime.Parse(temp[i].TimeStamp.ToString("yyyy-MM-dd HH:mm", cul));
        //            loggerDataViewModel.SiteId = s.SiteId;
        //            loggerDataViewModel.SiteName = s.SiteAliasName;
        //            lst.Add(loggerDataViewModel);
        //        }                
        //    }
        //    return lst;
        //}

        public IList<LoggerDataViewModel> GetComplexLoggerData(string siteID, DateTime startDate, DateTime endDate)
        {
            List<LoggerDataViewModel> listLoggerDataViewModel = new List<LoggerDataViewModel>();
            var site = _siteBL.GetSite(siteID);
            var loggerConfiguration = site.t_Logger_Configurations;
            double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
            if (site.LoggerId.Contains("__"))//inventia
            {
                startDate = startDate.AddHours(startHour).AddSeconds(1).AddSeconds(1);
                endDate = endDate.AddDays(1).AddHours(startHour).AddSeconds(1);
            }
            else
            {
                startDate = startDate.AddHours(startHour).AddSeconds(1);
                endDate = endDate.AddDays(1).AddHours(startHour);
            }
            List<t_Data_Logger> listForward = new List<t_Data_Logger>();
            List<t_Data_Logger> listReverse = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure1 = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure2 = new List<t_Data_Logger>();
            List<t_Data_Logger> listForwardIndex = new List<t_Data_Logger>();
            List<t_Data_Logger> listReverseIndex = new List<t_Data_Logger>();
            try
            {
                if (loggerConfiguration.ForwardFlow != null)
                {
                    string channelForward = "";
                    //string channelForward = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ForwardFlow);
                    channelForward = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "f").ChannelId;

                    listForward = _loggerDataBL.GetLoggerData(channelForward, startDate, endDate);
                    listForwardIndex = _loggerDataBL.GetLoggerIndexes(channelForward, startDate, endDate);
                }
            }
            catch (Exception e1)
            {
            }
            try
            {
                if (loggerConfiguration.ReverseFlow != null)
                {
                    string channelReverse = "";
                    //string channelReverse = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ReverseFlow);
                    channelReverse = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "r").ChannelId;

                    listReverse = _loggerDataBL.GetLoggerData(channelReverse, startDate, endDate);
                    listReverseIndex = _loggerDataBL.GetLoggerIndexes(channelReverse, startDate, endDate);
                }
            }
            catch (Exception e2)
            {
            }
            try
            {
                if (loggerConfiguration.Pressure1 != null)
                {
                    string channelPressure1 = "";
                    //string channelPressure1 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure1);
                    channelPressure1 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p1").ChannelId;

                    listPressure1 = _loggerDataBL.GetLoggerData(channelPressure1, startDate, endDate);
                }
            }
            catch (Exception e3)
            {
            }
            try
            {
                if (loggerConfiguration.Pressure2 != null)
                {
                    string channelPressure2 = "";
                    //string channelPressure2 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure2);
                    channelPressure2 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p2").ChannelId;

                    listPressure2 = _loggerDataBL.GetLoggerData(channelPressure2, startDate, endDate);
                }
            }
            catch (Exception e4)
            {
            }
            List<t_Data_Logger> temp = new List<t_Data_Logger>();
            if (listForward.Count != 0)
            {
                temp = listForward;
                goto t;
            }
            if (listReverse.Count != 0)
            {
                temp = listReverse;
                goto t;
            }
            if (listPressure1.Count != 0)
            {
                temp = listPressure1;
                goto t;
            }
            if (listPressure2.Count != 0)
            {
                temp = listPressure2;
            }
        t:
            if (listForward.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listForward.Add(t);
                }
            }
            if (listReverse.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listReverse.Add(t);
                }
            }
            if (listPressure1.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure1.Add(t);
                }
            }
            if (listPressure2.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure2.Add(t);
                }
            }
            if (listForwardIndex.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listForwardIndex.Add(t);
                }
            }
            if (listReverseIndex.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listReverseIndex.Add(t);
                }
            }
            //double interval = temp[1].TimeStamp.Subtract(temp[0].TimeStamp).TotalMinutes;
            //double mul = interval / 60;
            for (int i = 0; i < temp.Count; i++)
            {
                LoggerDataViewModel loggerDataViewModel = new LoggerDataViewModel();
                loggerDataViewModel.ForwardIndex = listForwardIndex[i].Value ?? 0;
                loggerDataViewModel.NetIndex = listForwardIndex[i].Value ?? 0 - listReverseIndex[i].Value ?? 0;
                loggerDataViewModel.FlowRate = listForward[i].Value ?? 0 - listReverse[i].Value ?? 0;
                loggerDataViewModel.Pressure = listPressure2[i].Value ?? listPressure1[i].Value ?? 0;
                loggerDataViewModel.ReverseIndex = listReverseIndex[i].Value ?? 0;
                loggerDataViewModel.TimeStamp = temp[i].TimeStamp;
                listLoggerDataViewModel.Add(loggerDataViewModel);
            }
            return listLoggerDataViewModel;
        }

        public List<LoggerDataViewModel> GetComplexLoggerDataForWebService(string siteID, DateTime startDate, DateTime endDate)
        {
            List<LoggerDataViewModel> listLoggerDataViewModel = new List<LoggerDataViewModel>();
            var site = _siteBL.GetSite(siteID);
            var loggerConfiguration = site.t_Logger_Configurations;
            double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
            if (site.LoggerId.Contains("__"))//inventia
            {
                startDate = startDate.AddHours(startHour).AddSeconds(1).AddMilliseconds(1);
                endDate = endDate.AddDays(1).AddHours(startHour).AddSeconds(1);
            }
            else
            {
                startDate = startDate.AddHours(startHour).AddMilliseconds(1);
                endDate = endDate.AddDays(1).AddHours(startHour);
            }
            List<t_Data_Logger> listForward = new List<t_Data_Logger>();
            List<t_Data_Logger> listReverse = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure1 = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure2 = new List<t_Data_Logger>();
            //List<t_Data_Logger> listForwardIndex = new List<t_Data_Logger>();
            //List<t_Data_Logger> listReverseIndex = new List<t_Data_Logger>();
            try
            {
                if (loggerConfiguration.ForwardFlow != null)
                {
                    string channelForward = "";
                    //string channelForward = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ForwardFlow);
                    channelForward = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "f").ChannelId;

                    listForward = _loggerDataBL.GetLoggerData(channelForward, startDate, endDate);
                    //listForwardIndex = _loggerDataBL.GetLoggerIndex(channelForward, startDate, endDate);
                }
            }
            catch (Exception e1)
            {
            }
            try
            {
                if (loggerConfiguration.ReverseFlow != null)
                {
                    string channelReverse = "";
                    //string channelReverse = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ReverseFlow);
                    channelReverse = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "r").ChannelId;

                    listReverse = _loggerDataBL.GetLoggerData(channelReverse, startDate, endDate);
                    //listReverseIndex = _loggerDataBL.GetLoggerIndex(channelReverse, startDate, endDate);
                }
            }
            catch (Exception e2)
            {
            }
            try
            {
                if (loggerConfiguration.Pressure1 != null)
                {
                    string channelPressure1 = "";
                    //string channelPressure1 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure1);
                    channelPressure1 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p1").ChannelId;

                    listPressure1 = _loggerDataBL.GetLoggerData(channelPressure1, startDate, endDate);
                }
            }
            catch (Exception e3)
            {
            }
            try
            {
                if (loggerConfiguration.Pressure2 != null)
                {
                    string channelPressure2 = "";
                    //string channelPressure2 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure2);
                    channelPressure2 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p2").ChannelId;

                    listPressure2 = _loggerDataBL.GetLoggerData(channelPressure2, startDate, endDate);
                }
            }
            catch (Exception e4)
            {
            }
            List<t_Data_Logger> temp = new List<t_Data_Logger>();
            if (listForward.Count != 0)
            {
                temp = listForward;
                goto t;
            }
            if (listReverse.Count != 0)
            {
                temp = listReverse;
                goto t;
            }
            if (listPressure1.Count != 0)
            {
                temp = listPressure1;
                goto t;
            }
            if (listPressure2.Count != 0)
            {
                temp = listPressure2;
            }
        t:
            if (listForward.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listForward.Add(t);
                }
            }
            if (listReverse.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listReverse.Add(t);
                }
            }
            if (listPressure1.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure1.Add(t);
                }
            }
            if (listPressure2.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure2.Add(t);
                }
            }
            //if (listForwardIndex.Count == 0)
            //{
            //    foreach (var item in temp)
            //    {
            //        t_Data_Logger t = new t_Data_Logger();
            //        t.TimeStamp = item.TimeStamp;
            //        listForwardIndex.Add(t);
            //    }
            //}
            //if (listReverseIndex.Count == 0)
            //{
            //    foreach (var item in temp)
            //    {
            //        t_Data_Logger t = new t_Data_Logger();
            //        t.TimeStamp = item.TimeStamp;
            //        listReverseIndex.Add(t);
            //    }
            //}
            //double interval = temp[1].TimeStamp.Subtract(temp[0].TimeStamp).TotalMinutes;
            //double mul = interval / 60;
            for (int i = 0; i < temp.Count; i++)
            {
                LoggerDataViewModel loggerDataViewModel = new LoggerDataViewModel();
                //loggerDataViewModel.ForwardIndex = listForwardIndex[i].Value ?? 0;
                //loggerDataViewModel.NetIndex = listForwardIndex[i].Value ?? 0 - listReverseIndex[i].Value ?? 0;
                loggerDataViewModel.ReverseFlow = listReverse[i].Value ?? 0;
                loggerDataViewModel.FlowRate = listForward[i].Value ?? 0 - listReverse[i].Value ?? 0;
                loggerDataViewModel.Pressure = listPressure2[i].Value ?? listPressure1[i].Value ?? 0;
                //loggerDataViewModel.ReverseIndex = listReverseIndex[i].Value ?? 0;
                loggerDataViewModel.TimeStamp = temp[i].TimeStamp;
                listLoggerDataViewModel.Add(loggerDataViewModel);
            }
            return listLoggerDataViewModel;
        }
	public List<LoggerDataViewModel> GetComplexLoggerDataForWebServiceApp(string siteID, string sDate, string eDate)
        {
            CultureInfo culture = new CultureInfo("en-GB");
            string dt = DateTime.Parse(sDate, culture).ToOADate().ToString();
            double oADate = double.Parse(dt);
            DateTime startDate = DateTime.FromOADate(oADate);

            string dt2 = DateTime.Parse(eDate, culture).ToOADate().ToString();
            double oADate2 = double.Parse(dt2);
            DateTime endDate = DateTime.FromOADate(oADate2);

            List<LoggerDataViewModel> listLoggerDataViewModel = new List<LoggerDataViewModel>();
            var site = _siteBL.GetSite(siteID);
            var loggerConfiguration = site.t_Logger_Configurations;
            double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
            if (site.LoggerId.Contains("__"))//inventia
            {
                startDate = startDate.AddHours(startHour).AddSeconds(1).AddMilliseconds(1);
                endDate = endDate.AddDays(1).AddHours(startHour).AddSeconds(1);
            }
            else
            {
                startDate = startDate.AddHours(startHour).AddMilliseconds(1);
                endDate = endDate.AddDays(1).AddHours(startHour);
            }
            List<t_Data_Logger> listForward = new List<t_Data_Logger>();
            List<t_Data_Logger> listReverse = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure1 = new List<t_Data_Logger>();
            List<t_Data_Logger> listPressure2 = new List<t_Data_Logger>();
            //List<t_Data_Logger> listForwardIndex = new List<t_Data_Logger>();
            //List<t_Data_Logger> listReverseIndex = new List<t_Data_Logger>();
            try
            {
                if (loggerConfiguration.ForwardFlow != null)
                {
                    string channelForward = "";
                    //string channelForward = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ForwardFlow);
                    channelForward = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "f").ChannelId;

                    listForward = _loggerDataBL.GetLoggerData(channelForward, startDate, endDate);
                    //listForwardIndex = _loggerDataBL.GetLoggerIndex(channelForward, startDate, endDate);
                }
            }
            catch (Exception e1)
            {
            }
            try
            {
                if (loggerConfiguration.ReverseFlow != null)
                {
                    string channelReverse = "";
                    //string channelReverse = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.ReverseFlow);
                    channelReverse = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "r").ChannelId;

                    listReverse = _loggerDataBL.GetLoggerData(channelReverse, startDate, endDate);
                    //listReverseIndex = _loggerDataBL.GetLoggerIndex(channelReverse, startDate, endDate);
                }
            }
            catch (Exception e2)
            {
            }
            try
            {
                if (loggerConfiguration.Pressure1 != null)
                {
                    string channelPressure1 = "";
                    //string channelPressure1 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure1);
                    channelPressure1 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p1").ChannelId;

                    listPressure1 = _loggerDataBL.GetLoggerData(channelPressure1, startDate, endDate);
                }
            }
            catch (Exception e3)
            {
            }
            try
            {
                if (loggerConfiguration.Pressure2 != null)
                {
                    string channelPressure2 = "";
                    //string channelPressure2 = loggerConfiguration.LoggerId + "_" + string.Format("{0:00}", loggerConfiguration.Pressure2);
                    channelPressure2 = _channelConfigurationBL.GetChannelConfigurationByType(loggerConfiguration.LoggerId, "p2").ChannelId;

                    listPressure2 = _loggerDataBL.GetLoggerData(channelPressure2, startDate, endDate);
                }
            }
            catch (Exception e4)
            {
            }
            List<t_Data_Logger> temp = new List<t_Data_Logger>();
            if (listForward.Count != 0)
            {
                temp = listForward;
                goto t;
            }
            if (listReverse.Count != 0)
            {
                temp = listReverse;
                goto t;
            }
            if (listPressure1.Count != 0)
            {
                temp = listPressure1;
                goto t;
            }
            if (listPressure2.Count != 0)
            {
                temp = listPressure2;
            }
        t:
            if (listForward.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listForward.Add(t);
                }
            }
            if (listReverse.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listReverse.Add(t);
                }
            }
            if (listPressure1.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure1.Add(t);
                }
            }
            if (listPressure2.Count == 0)
            {
                foreach (var item in temp)
                {
                    t_Data_Logger t = new t_Data_Logger();
                    t.TimeStamp = item.TimeStamp;
                    listPressure2.Add(t);
                }
            }
            //if (listForwardIndex.Count == 0)
            //{
            //    foreach (var item in temp)
            //    {
            //        t_Data_Logger t = new t_Data_Logger();
            //        t.TimeStamp = item.TimeStamp;
            //        listForwardIndex.Add(t);
            //    }
            //}
            //if (listReverseIndex.Count == 0)
            //{
            //    foreach (var item in temp)
            //    {
            //        t_Data_Logger t = new t_Data_Logger();
            //        t.TimeStamp = item.TimeStamp;
            //        listReverseIndex.Add(t);
            //    }
            //}
            //double interval = temp[1].TimeStamp.Subtract(temp[0].TimeStamp).TotalMinutes;
            //double mul = interval / 60;
            for (int i = 0; i < temp.Count; i++)
            {
                LoggerDataViewModel loggerDataViewModel = new LoggerDataViewModel();
                //loggerDataViewModel.ForwardIndex = listForwardIndex[i].Value ?? 0;
                //loggerDataViewModel.NetIndex = listForwardIndex[i].Value ?? 0 - listReverseIndex[i].Value ?? 0;
                loggerDataViewModel.ReverseFlow = listReverse[i].Value ?? 0;
                loggerDataViewModel.FlowRate = listForward[i].Value ?? 0 - listReverse[i].Value ?? 0;
                loggerDataViewModel.Pressure = listPressure2[i].Value ?? listPressure1[i].Value ?? 0;
                //loggerDataViewModel.ReverseIndex = listReverseIndex[i].Value ?? 0;
                loggerDataViewModel.TimeStamp = temp[i].TimeStamp;
                listLoggerDataViewModel.Add(loggerDataViewModel);
            }
            return listLoggerDataViewModel;
        }
    }
}