using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetChannelDataAcion
    {
        public IEnumerable<ChannelDataViewModel> GetChannelData(string channelId, string start, string end)
        {
            string str = "yyyy-MM-dd HH:mm";
            DateTime dateTime = DateTime.FromOADate(double.Parse(start.Replace('\u005F', '.')));
            DateTime dateTime1 = DateTime.FromOADate(double.Parse(end.Replace('\u005F', '.')));
            dateTime = dateTime.AddMinutes(1);
            dateTime1 = dateTime1.AddMinutes(1);
            List<ChannelDataViewModel> channelDataViewModels = new List<ChannelDataViewModel>();

            Connect connect = new Connect();

            try
            {
                string[] strArrays = new string[] { "select [timestamp],[value] from [t_Data_Logger_", channelId, "] where [timestamp] between '", dateTime.ToString(str), "' and '", dateTime1.ToString(str), "' order by [timestamp]" };
                connect.Connected();
                SqlDataReader sqlDataReader = connect.Select(string.Concat(strArrays));
                while (sqlDataReader.Read())
                {
                    ChannelDataViewModel channelDataViewModel = new ChannelDataViewModel()
                    {
                        Timestamp = (DateTime)sqlDataReader["timestamp"]
                    };
                    if (sqlDataReader["value"] != DBNull.Value)
                    {
                        channelDataViewModel.Value = new double?((double)sqlDataReader["value"]);
                    }
                    channelDataViewModels.Add(channelDataViewModel);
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

            return channelDataViewModels;
        }
    }
}