using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PMAC.BLL;
using System.Configuration;
using System.Data.SqlClient;

namespace PMAC.BLL
{
    /// <summary>
    /// Summary description for ComplexDataHelper
    /// </summary>
    public class ComplexDataHelper
    {
	LoggerDataHelper _loggerDataHelper = new LoggerDataHelper();
        ComplexDataBL _complexDataBL = new ComplexDataBL();
        LoggerConfigurationBL _loggerConfigurationBL = new LoggerConfigurationBL();
        SiteBL _siteBL = new SiteBL();
 MeterBL _meterBL = new MeterBL();
 public List<DataBilling> GetSumMonthCompanyBilling(DateTime startDate, DateTime endDate)
 {
     List<DataBilling> listDailyComplexDma = new List<DataBilling>();
     int totalMonth = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month) + 1;
     DateTime start;
     //  DateTime end;
     for (int i = 0; i < totalMonth; i++)
     {
         start = startDate.AddMonths(i);
         //DateTime startbilling = startDate.AddMonths(i + 1);
         // end = start.AddMonths(1).AddHours(-1);

         var list_in = GetSumMonthOutputByCompany(start, start).ToList();
         double sumbilling = GetSumdataBilling(start);
         if (list_in != null)
         {
             DataBilling dailyComplexDataDma = new DataBilling();
             dailyComplexDataDma.TimeStamp = startDate.AddMonths(i);
             dailyComplexDataDma.Value = list_in.Sum(d => d.Value ?? 0);
             dailyComplexDataDma.Billing = sumbilling;
             dailyComplexDataDma.exp = dailyComplexDataDma.Value - sumbilling;
             dailyComplexDataDma.score = (dailyComplexDataDma.exp / dailyComplexDataDma.Value) * 100;
             listDailyComplexDma.Add(dailyComplexDataDma);
         }
     }

     return listDailyComplexDma;

 }
 public double GetSumdataBilling(DateTime startDate)
 {
     double sum;    
     string thang = startDate.Month.ToString();
     string nam = startDate.Year.ToString();
     string connectionString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
     //tinh tong tan an
     using (SqlConnection connection = new SqlConnection(connectionString))
     {
          string cmdText = "select convert(float,sum([UseNumber])) as [UseNumber] from [zone]  where  Month([Period]) ='" + thang + "' and Year([Period]) ='" + nam + "' ";
         SqlCommand cmd = new SqlCommand(cmdText, connection);
         connection.Open();
         SqlDataReader rd = cmd.ExecuteReader();
         rd.Read();
         sum = (double)rd["UseNumber"];
         connection.Close();
     }
     
     return sum;
 }
public List<ReportDailyDataModel> GetSumMonthOutputByCompany(DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listDailyComplexDataViewModel = new List<ReportDailyDataModel>();
             var SiteList = _siteBL.GetSitesByCompany();
            //var SiteList = _siteBL.GetSites();
            foreach (var item in SiteList)
            {
                var site = _siteBL.GetSite(item.SiteId);
                var loggerConfiguration = site.t_Logger_Configurations;
                var loggerId = loggerConfiguration.LoggerId;

                var data = GetMonthlyComplexData2(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listDailyComplexDataViewModel.Add(d);
                }
            }
            return listDailyComplexDataViewModel.OrderBy(i => i.TimeStamp).ToList();
        }
 public List<DataBilling> GetMonthlyOutputDmaBilling(string consumerID, DateTime startDate, DateTime endDate)
        {
            List<DataBilling> listDailyComplexDma = new List<DataBilling>();
            int totalMonth = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month) + 1;
            DateTime start;
            //  DateTime end;
            for (int i = 0; i < totalMonth; i++)
            {
                start = startDate.AddMonths(i);
                //DateTime startbilling = startDate.AddMonths(i + 1);
                // end = start.AddMonths(1).AddHours(-1);

                var list_in = GetMonthOutputByCompany_multipe(consumerID, start, start).ToList();
                var list_out = GetMonthOutputDmaByCompany_multipe(consumerID, start, start).ToList();
                double billing = GetdataBilling(consumerID, start);
                //double billing = 0;
                //double consumer = GetConsumerBilling(consumerID, start);
                double consumer = 1000;
                if (list_in != null && list_out != null)
                {
                    DataBilling dailyComplexDataDma = new DataBilling();
                    dailyComplexDataDma.TimeStamp = startDate.AddMonths(i);
                    dailyComplexDataDma.Value = list_in.Sum(d => d.Value ?? 0) - list_out.Sum(d => d.Value ?? 0);
                    dailyComplexDataDma.Billing = billing;
                    dailyComplexDataDma.consumer = consumer;
                    dailyComplexDataDma.exp = dailyComplexDataDma.Value - billing;
                    var sumin = list_in.Sum(d => d.Value ?? 0);
                    // dailyComplexDataDma.score =(dailyComplexDataDma.exp/dailyComplexDataDma.Value)*100;
                    dailyComplexDataDma.score = (dailyComplexDataDma.exp / sumin) * 100;
                    listDailyComplexDma.Add(dailyComplexDataDma);
                }
            }

            return listDailyComplexDma;

        }
 public List<ReportDailyDataModel> GetMonthOutputByCompany_multipe(string CodeDma, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listDailyComplexDataViewModel = new List<ReportDailyDataModel>();
           // var SiteList = _siteBL.GetSitesByConsumerID(consumerID);
            var SiteList = _siteBL.GetSitesByDisplayGroupDma(CodeDma);
            foreach (var item in SiteList)
            {
                var site = _siteBL.GetSite(item.SiteId);
                var loggerConfiguration = site.t_Logger_Configurations;
                var loggerId = loggerConfiguration.LoggerId;

                var data = GetMonthlyComplexData2(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listDailyComplexDataViewModel.Add(d);
                }
            }
            return listDailyComplexDataViewModel.OrderBy(i => i.TimeStamp).ToList();
        }
        public List<ReportDailyDataModel> GetMonthOutputDmaByCompany_multipe(string consumerID, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listDailyComplexDataViewModel = new List<ReportDailyDataModel>();
            var SiteList = _siteBL.GetSitesOutByConsumerId(consumerID);
            foreach (var item in SiteList)
            {
                var site = _siteBL.GetSite(item.SiteId);
                var loggerConfiguration = site.t_Logger_Configurations;
                var loggerId = loggerConfiguration.LoggerId;

                var data = GetMonthlyComplexData2(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listDailyComplexDataViewModel.Add(d);

                }
            }
            return listDailyComplexDataViewModel.OrderBy(i => i.TimeStamp).ToList();
        }
        public double GetdataBilling(string dma, DateTime startDate)
        {
            double sum;
            //string test = "An Vien";
            string connectionString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
            string thang = startDate.Month.ToString();
            string nam = startDate.Year.ToString();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string cmdText = "select convert(float,sum([UseNumber])) as [UseNumber] from [zone]  where [zone]='" + dma + "' and Month([Period]) ='" + thang + "' and Year([Period]) ='" + nam + "' ";
                SqlCommand cmd = new SqlCommand(cmdText, connection);
                connection.Open();
                SqlDataReader rd = cmd.ExecuteReader();
                rd.Read();
                sum = (double)rd["UseNumber"];
                connection.Close();
                
            }
            return sum;
        }
        //dem so khach hang theo DMA
        //public double GetConsumerBilling(string dma, DateTime startDate)
        //{
        //    double sum;
        //    string connectionString = ConfigurationManager.ConnectionStrings["DBbilling"].ConnectionString;
        //    string thang = startDate.Month.ToString();
        //    string nam = startDate.Year.ToString();
        //    using (SqlConnection connection = new SqlConnection(connectionString))
        //    {
        //        string cmdText = "select convert(float,count(KH.IDKH)) as [UserNum] from TIEUTHU AS TT ,KHACHHANG AS KH where TT.IDKH = KH.IDKH AND KH.DMAID = '" + dma + "' AND TT.THANG ='" + thang + "' AND TT.NAM ='" + nam + "' ";
        //        SqlCommand cmd = new SqlCommand(cmdText, connection);
        //        connection.Open();
        //        SqlDataReader rd = cmd.ExecuteReader();
        //        rd.Read();
        //        sum = (double)rd["UserNum"];
        //        connection.Close();
        //    }
        //    return sum;
        //}
 public List<ReportDailyDma> GetDailyOutputDma(string consumerID, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDma> listDailyComplexDma = new List<ReportDailyDma>();
            int totalDay = Convert.ToInt32(endDate.Subtract(startDate).TotalDays) + 1;
            // var list_input = GetDailyOutputByCompany_multipe(consumerID, startDate, endDate);
            // var list_output = GetDailyOutputDmaByCompany_multipe(consumerID, startDate, endDate);
            DateTime start;
            // DateTime end;
            for (int i = 0; i < totalDay; i++)
            {
                start = startDate.AddDays(i);
                // end = start.AddDays(1).AddHours(-1);
                var list_in = GetDailyOutputByCompany_multipe(consumerID, start, start).ToList();
                var list_out = GetDailyOutputDmaByCompany_multipe(consumerID, start, start).ToList();
                if (list_in != null && list_out != null)
                {
                    ReportDailyDma dailyComplexDataDma = new ReportDailyDma();
                    dailyComplexDataDma.TimeStamp = startDate.AddDays(i);
                    dailyComplexDataDma.Value = list_in.Sum(d => d.Value ?? 0) - list_out.Sum(d => d.Value ?? 0);

                    listDailyComplexDma.Add(dailyComplexDataDma);
                }
            }
            
            return listDailyComplexDma;

        }
public List<ReportDailyDataModel> GetDailyOutputByCompany_multipe(string consumerID, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listDailyComplexDataViewModel = new List<ReportDailyDataModel>();
            var SiteList = _siteBL.GetSitesByDisplayGroupDma(consumerID);
            foreach (var item in SiteList)
            {
                var site = _siteBL.GetSite(item.SiteId);
                var loggerConfiguration = site.t_Logger_Configurations;
                var loggerId = loggerConfiguration.LoggerId;

                var data = GetDailyComplexData2(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listDailyComplexDataViewModel.Add(d);
                }
            }
            return listDailyComplexDataViewModel.OrderBy(i => i.TimeStamp).ToList();
        }
        public List<ReportDailyDataModel> GetDailyOutputDmaByCompany_multipe(string consumerID, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listDailyComplexDataViewModel = new List<ReportDailyDataModel>();
            var SiteList = _siteBL.GetSitesOutByConsumerId(consumerID);
            foreach (var item in SiteList)
            {
                var site = _siteBL.GetSite(item.SiteId);
                var loggerConfiguration = site.t_Logger_Configurations;
                var loggerId = loggerConfiguration.LoggerId;

                var data = GetDailyComplexData2(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listDailyComplexDataViewModel.Add(d);
                }
            }
            return listDailyComplexDataViewModel.OrderBy(i => i.TimeStamp).ToList();
        }
 public IList<ReportDailyDataModel> GetDailyComplexData2(string loggerID, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listDailyComplexDataViewModel = new List<ReportDailyDataModel>();
            int totalDay = Convert.ToInt32(endDate.Subtract(startDate).TotalDays) + 1;
            var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
            if (loggerConfiguration != null)
            {
                var site = _siteBL.GetSite(loggerConfiguration.SiteId);
                var mask = "";
                var size = (short)0;
                var serial = site.MeterSerial;
                var rowmeter = _meterBL.GetMeter(serial);
                if (rowmeter == null)
                {
                    mask = String.Empty;
                    size = (short)0;
                }
                else
                {
                    mask = rowmeter.Marks;
                    size = (short)rowmeter.Size;
                }
                double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
                if (loggerConfiguration.LoggerId.Contains("__"))//Inventia
                {
                    startDate = startDate.AddSeconds(1).AddHours(startHour + 1);
                    endDate = endDate.AddSeconds(1).AddDays(1).AddHours(startHour);
                }
                else
                {
                    startDate = startDate.AddHours(startHour + 1);
                    endDate = endDate.AddDays(1).AddHours(startHour);
                }
                var listComplexData = _complexDataBL.GetComplexData(loggerID, startDate, endDate);
                DateTime start;
                DateTime end;
                for (int i = 0; i < totalDay; i++)
                {
                    start = startDate.AddDays(i);
                    end = start.AddDays(1).AddHours(-1);
                    var list = listComplexData.Where(d => d.TimeStamp >= start && d.TimeStamp <= end).ToList();
                    if (list != null && list.Count != 0 && site != null)
                    {
                        // ComplexDataViewModel dailyComplexDataViewModel = new ComplexDataViewModel();
                        ReportDailyDataModel dailyComplexDataViewModel = new ReportDailyDataModel();
                        dailyComplexDataViewModel.Location = site.Location;
                        dailyComplexDataViewModel.SiteId = site.SiteId;
                        dailyComplexDataViewModel.Size = size;
                        dailyComplexDataViewModel.Marks = mask;
                        dailyComplexDataViewModel.TimeStamp = startDate.AddDays(i);
                        dailyComplexDataViewModel.Value = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                        listDailyComplexDataViewModel.Add(dailyComplexDataViewModel);
                    }
                }
            }
            return listDailyComplexDataViewModel;
        }
 	public List<ReportDailyDataModel> GetMonthOutputByCompany_multipe2(string consumerID, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listDailyComplexDataViewModel = new List<ReportDailyDataModel>();
            var SiteList = _siteBL.GetSitesByDisplayGroupDma(consumerID);
            foreach (var item in SiteList)
            {
                var site = _siteBL.GetSite(item.SiteId);
                var loggerConfiguration = site.t_Logger_Configurations;
                var loggerId = loggerConfiguration.LoggerId;

                var data = GetMonthlyComplexData2(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listDailyComplexDataViewModel.Add(d);
                }
            }
            var SiteListOut = _siteBL.GetSitesOutByConsumerId(consumerID);
            foreach (var itemOut in SiteListOut)
            {
                var siteOut = _siteBL.GetSite(itemOut.SiteId);
                var loggerConfigurationOut = siteOut.t_Logger_Configurations;
                var loggerIdOut = loggerConfigurationOut.LoggerId;

                var dataOut = GetMonthlyComplexDataOut(loggerIdOut, startDate, endDate);

                foreach (var e in dataOut)
                {
                    listDailyComplexDataViewModel.Add(e);

                }
            }
            return listDailyComplexDataViewModel.OrderBy(i => i.TimeStamp).ToList();
        }
 public IList<ReportDailyDataModel> GetMonthlyComplexDataOut(string loggerID, DateTime startDate, DateTime endDate)
        {
            List<ReportDailyDataModel> listMonthlyComplexDataViewModel = new List<ReportDailyDataModel>();
            int totalMonth = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month) + 1;
            var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
            if (loggerConfiguration != null)
            {
                var site = _siteBL.GetSite(loggerConfiguration.SiteId);
                var mask = "";
                var size = (short)0;
                var inout = "out";
                var serial = site.MeterSerial;
                var rowmeter = _meterBL.GetMeter(serial);
                if (rowmeter == null)
                {
                    mask = String.Empty;
                    size = (short)0;
                }
                else
                {
                    mask = rowmeter.Marks;
                    size = (short)rowmeter.Size;
                }

                DateTime start;
                DateTime startfirst;
                for (int i = 0; i < totalMonth; i++)
                {
                    startfirst = startDate.AddMonths(i - 1);
                    start = startDate.AddMonths(i);

                    var chisodau = _loggerDataHelper.GetComplexLoggerData2(loggerID, startfirst, startfirst);
                    var chisocuoi = _loggerDataHelper.GetComplexLoggerData2(loggerID, start, start);
                    if (chisodau != null && chisodau.Count != 0)
                    {
                        ReportDailyDataModel monthlyComplexDataViewModel = new ReportDailyDataModel();
                        monthlyComplexDataViewModel.Location = site.Location;
                        monthlyComplexDataViewModel.SiteId = site.SiteId;
                        monthlyComplexDataViewModel.Size = size;
                        monthlyComplexDataViewModel.Marks = mask;
                        monthlyComplexDataViewModel.inout = inout;
                        monthlyComplexDataViewModel.TimeStamp = startDate.AddMonths(i);
                        //monthlyComplexDataViewModel.Value = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                        monthlyComplexDataViewModel.Value = -(chisocuoi.Sum(d => d.NetIndex ?? 0) - chisodau.Sum(d => d.NetIndex ?? 0));

                        listMonthlyComplexDataViewModel.Add(monthlyComplexDataViewModel);
                    }
                }
            }
            return listMonthlyComplexDataViewModel;
        }
    //public IList<ReportDailyDataModel> GetMonthlyComplexData2(string loggerID, DateTime startDate, DateTime endDate)
    //    {
    //        List<ReportDailyDataModel> listMonthlyComplexDataViewModel = new List<ReportDailyDataModel>();
    //        int totalMonth = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month) + 1;
    //        var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
    //        if (loggerConfiguration != null)
    //        {
    //            var site = _siteBL.GetSite(loggerConfiguration.SiteId);
    //            var mask = "";
    //            var size = (short)0;
    //            var inout = "in";
    //            var serial = site.MeterSerial;
    //            var rowmeter = _meterBL.GetMeter(serial);
    //            if (rowmeter == null)
    //            {
    //                mask = String.Empty;
    //                size = (short)0;
    //            }
    //            else
    //            {
    //                mask = rowmeter.Marks;
    //                size = (short)rowmeter.Size;
    //            }

    //            DateTime start;
    //            DateTime startfirst;
    //            for (int i = 0; i < totalMonth; i++)
    //            {
    //                startfirst = startDate.AddMonths(i - 1);
    //                start = startDate.AddMonths(i);

    //                var chisodau = _loggerDataHelper.GetComplexLoggerData2(loggerID, startfirst, startfirst);
    //                var chisocuoi = _loggerDataHelper.GetComplexLoggerData2(loggerID, start, start);
    //                if (chisodau != null && chisodau.Count != 0)
    //                {
    //                    ReportDailyDataModel monthlyComplexDataViewModel = new ReportDailyDataModel();
    //                    monthlyComplexDataViewModel.Location = site.Location;
    //                    monthlyComplexDataViewModel.SiteId = site.SiteId;
    //                    monthlyComplexDataViewModel.Size = size;
    //                    monthlyComplexDataViewModel.Marks = mask;
    //                    monthlyComplexDataViewModel.inout = inout;
    //                    monthlyComplexDataViewModel.TimeStamp = startDate.AddMonths(i);
    //                    //monthlyComplexDataViewModel.Value = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
    //                    monthlyComplexDataViewModel.Value = chisocuoi.Sum(d => d.NetIndex ?? 0) - chisodau.Sum(d => d.NetIndex ?? 0);

    //                    listMonthlyComplexDataViewModel.Add(monthlyComplexDataViewModel);
    //                }
    //            }
    //        }
    //        return listMonthlyComplexDataViewModel;
    //    }
 public IList<ReportDailyDataModel> GetMonthlyComplexData2(string loggerID, DateTime startDate, DateTime endDate)
 {
     List<ReportDailyDataModel> listMonthlyComplexDataViewModel = new List<ReportDailyDataModel>();
     int totalMonth = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month) + 1;
     var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
     if (loggerConfiguration != null)
     {
         var site = _siteBL.GetSite(loggerConfiguration.SiteId);
         double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
         double startDay = Convert.ToDouble(site.StartDay);
         endDate = endDate.AddMonths(1).AddDays(startDay).AddHours(startHour);
         var mask = "";
         var size = (short)0;
         var inout = "in";
         var serial = site.MeterSerial;
         var rowmeter = _meterBL.GetMeter(serial);
         if (rowmeter == null)
         {
             mask = String.Empty;
             size = (short)0;
         }
         else
         {
             mask = rowmeter.Marks;
             size = (short)rowmeter.Size;
         }
         if (site.LoggerId.Contains("__"))//Inventia
         {
             startDate = startDate.AddDays(startDay - 1).AddHours(startHour + 1).AddSeconds(1);
             endDate = endDate.AddSeconds(1);
         }
         else
         {
             startDate = startDate.AddDays(startDay - 1).AddHours(startHour + 1);
         }

         var listComplexData = _complexDataBL.GetComplexData(loggerID, startDate, endDate);
         DateTime start;
         DateTime end;
         for (int i = 0; i < totalMonth; i++)
         {
             start = startDate.AddMonths(i);
             end = start.AddMonths(1).AddHours(-1);
             var list = listComplexData.Where(d => d.TimeStamp >= start && d.TimeStamp <= end).ToList();

             if (list != null && list.Count != 0)
             {
                 ReportDailyDataModel monthlyComplexDataViewModel = new ReportDailyDataModel();
                 monthlyComplexDataViewModel.Location = site.Location;
                 monthlyComplexDataViewModel.SiteId = site.SiteId;
                 monthlyComplexDataViewModel.Size = size;
                 monthlyComplexDataViewModel.Marks = mask;
                 monthlyComplexDataViewModel.inout = inout;
                 monthlyComplexDataViewModel.TimeStamp = startDate.AddMonths(i);
                 //monthlyComplexDataViewModel.Value = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                 // monthlyComplexDataViewModel.Value = chisocuoi.Sum(d => d.NetIndex ?? 0) - chisodau.Sum(d => d.NetIndex ?? 0);
                 monthlyComplexDataViewModel.Value = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                 listMonthlyComplexDataViewModel.Add(monthlyComplexDataViewModel);
             }
         }
     }
     return listMonthlyComplexDataViewModel;
 }
        public IList<ComplexDataViewModel> GetDailyComplexData_Multiple(List<string> loggerIds, DateTime startDate, DateTime endDate)
        {
            List<ComplexDataViewModel> listDailyComplexDataViewModel_Multiple = new List<ComplexDataViewModel>();

            foreach (var loggerId in loggerIds)
            {
                var data = GetDailyComplexData(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listDailyComplexDataViewModel_Multiple.Add(d);
                }
            }

            return listDailyComplexDataViewModel_Multiple.OrderBy(i => i.TimeStamp).ToList();
        }

        public IList<ComplexDataViewModel> GetDailyComplexData(string loggerID, DateTime startDate, DateTime endDate)
        {
            List<ComplexDataViewModel> listDailyComplexDataViewModel = new List<ComplexDataViewModel>();
            int totalDay = Convert.ToInt32(endDate.Subtract(startDate).TotalDays) + 1;
            var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
            var site = _siteBL.GetSite(loggerConfiguration.SiteId);
            double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
            if (loggerConfiguration.LoggerId.Contains("__"))//Inventia
            {
                startDate = startDate.AddSeconds(1).AddHours(startHour + 1);
                endDate = endDate.AddSeconds(1).AddDays(1).AddHours(startHour);
                
            }
            else
            {
                startDate = startDate.AddHours(startHour + 1);
                endDate = endDate.AddDays(1).AddHours(startHour);

                
            }
            var listComplexData = _complexDataBL.GetComplexData(loggerID, startDate, endDate);
            DateTime start;
            DateTime end;
            for (int i = 0; i < totalDay; i++)
            {
                start = startDate.AddDays(i);
                end = start.AddDays(1).AddHours(-1);
                var list = listComplexData.Where(d => d.TimeStamp >= start && d.TimeStamp <= end).ToList();
                if (list != null && list.Count != 0)
                {
                    ComplexDataViewModel dailyComplexDataViewModel = new ComplexDataViewModel();
                    dailyComplexDataViewModel.Location = site.Location;
                    dailyComplexDataViewModel.SiteID = site.SiteId;
                    dailyComplexDataViewModel.SiteAliasName = site.SiteAliasName;
                    dailyComplexDataViewModel.TimeStamp = startDate.AddDays(i);
                    dailyComplexDataViewModel.MinFlowRate = list.Min(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                    dailyComplexDataViewModel.MaxFlowRate = list.Max(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                    dailyComplexDataViewModel.Output = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                    dailyComplexDataViewModel.MinPressure = list.Min(d => d.MinPressure2 ?? d.MinPressure1);
                    dailyComplexDataViewModel.MaxPressure = list.Max(d => d.MaxPressure2 ?? d.MaxPressure1);
                    listDailyComplexDataViewModel.Add(dailyComplexDataViewModel);
                }
            }
            return listDailyComplexDataViewModel;
        }

        public List<ComplexDataViewModel> GetDailyComplexDataDma(string CodeDma, DateTime startDate, DateTime endDate)
        {
            List<ComplexDataViewModel> listDailyComplexDataViewModel = new List<ComplexDataViewModel>();
           
            int totalDay = Convert.ToInt32(endDate.Subtract(startDate).TotalDays) + 1;
           var SiteList = _siteBL.GetSitesByDisplayGroupDma(CodeDma);
           foreach (var item in SiteList)
           {
               DateTime sdate = startDate;
               DateTime eday = endDate;

               var site = _siteBL.GetSite(item.SiteId);
               var loggerConfiguration = site.t_Logger_Configurations;
              // var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
              // var site = _siteBL.GetSite(loggerConfiguration.SiteId);

               double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
               if (loggerConfiguration.LoggerId.Contains("__"))//Inventia
               {
                   sdate = sdate.AddSeconds(1).AddHours(startHour + 1);
                   eday = eday.AddSeconds(1).AddDays(1).AddHours(startHour);
               }
               else
               {
                   sdate = sdate.AddHours(startHour + 1);
                   eday = eday.AddDays(1).AddHours(startHour);
                   
               }
               var listComplexData = _complexDataBL.GetComplexData(loggerConfiguration.LoggerId, sdate, eday);
               List<ComplexDataViewModel> listDailyComplexDataViewModeltemp = new List<ComplexDataViewModel>();
               DateTime start;
               DateTime end;
              
               for (int i = 0; i < totalDay; i++)
               {
                   start = sdate.AddDays(i);
                   end = start.AddDays(1).AddHours(-1);
                   var list = listComplexData.Where(d => d.TimeStamp >= start && d.TimeStamp <= end).ToList();

                   if (list != null && list.Count != 0)
                   {
                       ComplexDataViewModel dailyComplexDataViewModeltemp = new ComplexDataViewModel();
                       dailyComplexDataViewModeltemp.Location = site.Location;
                       dailyComplexDataViewModeltemp.SiteID = site.SiteId;
                       dailyComplexDataViewModeltemp.SiteAliasName = site.SiteAliasName;
                       dailyComplexDataViewModeltemp.TimeStamp = startDate.AddDays(i);
                       dailyComplexDataViewModeltemp.MinFlowRate = list.Min(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                       dailyComplexDataViewModeltemp.MaxFlowRate = list.Max(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                       dailyComplexDataViewModeltemp.Output = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                       dailyComplexDataViewModeltemp.MinPressure = list.Min(d => d.MinPressure2 ?? d.MinPressure1);
                       dailyComplexDataViewModeltemp.MaxPressure = list.Max(d => d.MaxPressure2 ?? d.MaxPressure1);
                       listDailyComplexDataViewModeltemp.Add(dailyComplexDataViewModeltemp);
                   }
               }
          
            ComplexDataViewModel dailyComplexDataViewModel = new ComplexDataViewModel();
            dailyComplexDataViewModel.Location = site.Location;
            dailyComplexDataViewModel.SiteID = site.SiteId;
            dailyComplexDataViewModel.SiteAliasName = site.SiteAliasName;
            dailyComplexDataViewModel.TimeStamp = startDate;
            dailyComplexDataViewModel.MinFlowRate = listDailyComplexDataViewModeltemp.Min(d => d.MinFlowRate);
            dailyComplexDataViewModel.MaxFlowRate = listDailyComplexDataViewModeltemp.Max(d => d.MaxFlowRate);
            dailyComplexDataViewModel.Output = listDailyComplexDataViewModeltemp.Sum(o => o.Output);
            dailyComplexDataViewModel.MinPressure = listDailyComplexDataViewModeltemp.Min(d => d.MinPressure);
            dailyComplexDataViewModel.MaxPressure = listDailyComplexDataViewModeltemp.Max(d => d.MaxPressure);
            listDailyComplexDataViewModel.Add(dailyComplexDataViewModel);
           }//end foeach
            return listDailyComplexDataViewModel;
        }
        public IList<ComplexDataViewModel> GetMonthlyComplexData_Multiple(List<string> loggerIds, DateTime startDate, DateTime endDate)
        {
            List<ComplexDataViewModel> listMonthlyComplexDataViewModel_Multiple = new List<ComplexDataViewModel>();

            foreach (var loggerId in loggerIds)
            {
                var data = GetMonthlyComplexData(loggerId, startDate, endDate);

                foreach (var d in data)
                {
                    listMonthlyComplexDataViewModel_Multiple.Add(d);
                }
            }

            return listMonthlyComplexDataViewModel_Multiple.OrderBy(i => i.TimeStamp).ToList();
        }

        public IList<ComplexDataViewModel> GetMonthlyComplexData(string loggerID, DateTime startDate, DateTime endDate)
        {
            List<ComplexDataViewModel> listMonthlyComplexDataViewModel = new List<ComplexDataViewModel>();
            int totalMonth = (endDate.Year - startDate.Year) * 12 + (endDate.Month - startDate.Month) + 1;
            var loggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(loggerID);
            var site = _siteBL.GetSite(loggerConfiguration.SiteId);
            double startHour = Convert.ToDouble(loggerConfiguration.StartHour);
            double startDay = Convert.ToDouble(site.StartDay);
            endDate = endDate.AddMonths(1).AddDays(startDay).AddHours(startHour);

            if (site.LoggerId.Contains("__"))//Inventia
            {
                startDate = startDate.AddDays(startDay - 1).AddHours(startHour + 1).AddSeconds(1);
                endDate = endDate.AddSeconds(1);
            }
            else
            {
                startDate = startDate.AddDays(startDay - 1).AddHours(startHour + 1);
            }

            var listComplexData = _complexDataBL.GetComplexData(loggerID, startDate, endDate);
            DateTime start;
            DateTime end;
            for (int i = 0; i < totalMonth; i++)
            {
                start = startDate.AddMonths(i);
                end = start.AddMonths(1).AddHours(-1);
                var list = listComplexData.Where(d => d.TimeStamp >= start && d.TimeStamp <= end).ToList();
                if (list != null && list.Count != 0)
                {
                    ComplexDataViewModel monthlyComplexDataViewModel = new ComplexDataViewModel();
                    monthlyComplexDataViewModel.Location = site.Location;
                    monthlyComplexDataViewModel.SiteID = site.SiteId;
                    monthlyComplexDataViewModel.SiteAliasName = site.SiteAliasName;
                    monthlyComplexDataViewModel.TimeStamp = startDate.AddMonths(i);
                    monthlyComplexDataViewModel.MinFlowRate = list.Min(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                    monthlyComplexDataViewModel.MaxFlowRate = list.Max(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                    monthlyComplexDataViewModel.Output = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                    monthlyComplexDataViewModel.MinPressure = list.Min(d => d.MinPressure2 ?? d.MinPressure1);
                    monthlyComplexDataViewModel.MaxPressure = list.Max(d => d.MinPressure2 ?? d.MinPressure1);
                    listMonthlyComplexDataViewModel.Add(monthlyComplexDataViewModel);
                }
            }
            return listMonthlyComplexDataViewModel;
        }
    }
}