using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetDailyComplexDataAction
    {
        public IEnumerable<ComplexDataViewModelkq> GetDailyComplexData(string loggerID, string startDate, string endDate)
        {
            List<ComplexDataViewModel> listDailyComplexDataViewModel = new List<ComplexDataViewModel>();
            List<ComplexDataViewModelkq> listDailyComplexDataViewModelkq = new List<ComplexDataViewModelkq>();
            string dtFormat = "yyyy-MM-dd HH:mm";

            DateTime dStart = DateTime.FromOADate(double.Parse(startDate.Replace('_', '.')));
            DateTime dEnd = DateTime.FromOADate(double.Parse(endDate.Replace('_', '.')));

            int shour = dStart.Hour - 1;
            int sminute = dStart.Minute;
            dStart = dStart.AddHours(-shour).AddMinutes(-sminute);

            int ehour = dEnd.Hour;
            int eminute = dEnd.Minute;
            dEnd = dEnd.AddDays(1).AddHours(-ehour).AddMinutes(-eminute);


            int totalDay = Convert.ToInt32(dEnd.Subtract(dStart).TotalDays) + 1;

            Connect connect = new Connect();

            try
            {
                string cmdText2 = "select [Baseline] from [t_Sites] where [loggerId]='" + loggerID + "'";
                connect.Connected();

                SqlDataReader rd2 = connect.Select(cmdText2);
                double? bl = 0;
                while (rd2.Read())
                {
                    if (rd2["Baseline"] != DBNull.Value)
                        bl = (double)rd2["Baseline"];

                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }


            try
            {
                string cmdText = "select [timeStamp],[forwardFlow],[reverseFlow],[minForwardFlow],[minreverseFlow],[maxforwardFlow],[maxreverseFlow],[minpressure1],[minpressure2] from [t_Data_Complexes] where [loggerId]='" + loggerID + "' and [timestamp] between '"
                    + dStart.ToString(dtFormat)
                    + "' and '"
                    + dEnd.ToString(dtFormat)
                    + "' order by [timestamp]";

                connect.Connected();

                SqlDataReader rd = connect.Select(cmdText);
                while (rd.Read())
                {
                    ComplexDataViewModel c = new ComplexDataViewModel();
                    c.TimeStamp = (DateTime)rd["timeStamp"];
                    c.ForwardFlow = (double)rd["forwardFlow"];
                    c.ReverseFlow = (double)rd["reverseFlow"];
                    c.MinForwardFlow = (double)rd["minForwardFlow"];
                    c.MinreverseFlow = (double)rd["minreverseFlow"];
                    c.MaxforwardFlow = (double)rd["maxforwardFlow"];
                    c.MaxreverseFlow = (double)rd["maxreverseFlow"];
                    c.Minpressure1 = (double)rd["minpressure1"];
                    c.Minpressure2 = (double)rd["minpressure2"];
                    //if (rd["pressure1"] != DBNull.Value)
                    //    c.Press1 = (bool)rd["pressure1"];


                    listDailyComplexDataViewModel.Add(c);
                }

            }
            catch (SqlException ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }

            DateTime start;
            DateTime end;
            for (int i = 0; i < totalDay; i++)
            {
                start = dStart.AddDays(i);
                end = start.AddDays(1).AddHours(-1);


                DateTime startMNF = start.AddHours(1);//02:00
                DateTime endMNF = start.AddHours(3);//04:00
                var listMNF = listDailyComplexDataViewModel.Where(d => d.TimeStamp >= startMNF && d.TimeStamp <= endMNF).ToList();

                var list = listDailyComplexDataViewModel.Where(d => d.TimeStamp >= start && d.TimeStamp <= end).ToList();

                if (list != null && list.Count != 0)
                {
                    ComplexDataViewModelkq dailyComplexDataViewModel = new ComplexDataViewModelkq();
                    dailyComplexDataViewModel.TimeStamp = dStart.AddDays(i);
                    dailyComplexDataViewModel.Output = list.Sum(d => d.ForwardFlow ?? 0) - list.Sum(d => d.ReverseFlow ?? 0);
                    dailyComplexDataViewModel.MinFlowRate = list.Min(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                    dailyComplexDataViewModel.MinPressure = list.Min(d => d.Minpressure2 ?? d.Minpressure1);
                    dailyComplexDataViewModel.MaxFlowRate = list.Max(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                    dailyComplexDataViewModel.MaxPressure = list.Max(d => d.Minpressure2 ?? d.Minpressure1);
                    dailyComplexDataViewModel.MNF = listMNF.Min(d => d.ForwardFlow ?? 0 - d.ReverseFlow ?? 0);
                    listDailyComplexDataViewModelkq.Add(dailyComplexDataViewModel);
                }
            }

            return listDailyComplexDataViewModelkq;
        }
    }

}