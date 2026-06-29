using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetMultipleChannelsDataAction
    {
        public IEnumerable<ChannelMultipleDataViewModel> GetMultipleChannelsData(string listChannelId, string start, string end)
        {
            string str = "yyyy-MM-dd HH:mm";
            DateTime dateTime = DateTime.FromOADate(double.Parse(start.Replace('\u005F', '.')));
            DateTime dateTime1 = DateTime.FromOADate(double.Parse(end.Replace('\u005F', '.')));
            dateTime = dateTime.AddMinutes(1);
            dateTime1 = dateTime1.AddMinutes(1);
            string[] strArrays = listChannelId.Split(new char[] { '|' });
            List<ChannelMultipleDataViewModel> channelMultipleDataViewModels = new List<ChannelMultipleDataViewModel>();

            Connect connect = new Connect();

            try
            {
                string str1 = "";
                string str2 = "";
                for (int i = 0; i < (int)strArrays.Length; i++)
                {
                    if (i == (int)strArrays.Length - 1)
                    {
                        string str3 = str1;
                        string[] strArrays1 = new string[] { str3, "SELECT*,", i.ToString(), " as col FROM [t_Data_Logger_", strArrays[i], "] where [Timestamp] between '", dateTime.ToString(str), "' and '", dateTime1.ToString(str), "'" };
                        str1 = string.Concat(strArrays1);
                        str2 = string.Concat(str2, "[", i.ToString(), "]");
                    }
                    else
                    {
                        string str4 = str1;
                        string[] strArrays2 = new string[] { str4, "SELECT*,", i.ToString(), " as col FROM [t_Data_Logger_", strArrays[i], "] where [Timestamp] between '", dateTime.ToString(str), "' and '", dateTime1.ToString(str), "' UNION " };
                        str1 = string.Concat(strArrays2);
                        str2 = string.Concat(str2, "[", i.ToString(), "],");
                    }
                }
                string str5 = string.Concat("SELECT * FROM (", str1);
                str5 = string.Concat(str5, ") AS myTBL ");
                str5 = string.Concat(str5, "PIVOT(sum(Value) ");
                str5 = string.Concat(str5, "FOR col IN (", str2, ")");
                str5 = string.Concat(str5, ") AS myTable order by [Timestamp]");

                connect.Connected();
                SqlDataReader sqlDataReader = connect.Select(str5);
                while (sqlDataReader.Read())
                {
                    ChannelMultipleDataViewModel channelMultipleDataViewModel = new ChannelMultipleDataViewModel();
                    List<double?> nullables = new List<double?>();
                    channelMultipleDataViewModel.Timestamp = (DateTime)sqlDataReader["timestamp"];
                    for (int j = 0; j < (int)strArrays.Length; j++)
                    {
                        if (sqlDataReader[j.ToString()] == DBNull.Value)
                        {
                            nullables.Add(null);
                        }
                        else
                        {
                            nullables.Add(new double?((double)sqlDataReader[j.ToString()]));
                        }
                    }
                    channelMultipleDataViewModel.Values = nullables;
                    channelMultipleDataViewModels.Add(channelMultipleDataViewModel);
                }
            }
            catch(SqlException ex)
            {
                throw ex;
            }
            finally
            {
                connect.DisConnected();
            }
           
            return channelMultipleDataViewModels;
        }
    }
}