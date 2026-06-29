using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetChannelByIdAction
    {
        public IEnumerable<ChannelViewModel> GetChannelById(string id)
        {
            List<ChannelViewModel> channelViewModels = new List<ChannelViewModel>();

            Connect connect = new Connect();

            try
            {
                string str = string.Concat("select [channelId],[channelName],[pressure1],[pressure2],[timestamp],[lastValue],[unit],[indexTimestamp],[lastIndex] from [t_channel_configurations] where [channelId]='", id, "' order by [channelName]");
                connect.Connected();

                SqlDataReader sqlDataReader = connect.Select(str);
                while (sqlDataReader.Read())
                {
                    ChannelViewModel channelViewModel = new ChannelViewModel()
                    {
                        ChannelId = (string)sqlDataReader["channelId"],
                        ChannelName = (string)sqlDataReader["channelName"]
                    };
                    if (sqlDataReader["pressure1"] != DBNull.Value)
                    {
                        channelViewModel.Press1 = new bool?((bool)sqlDataReader["pressure1"]);
                    }
                    if (sqlDataReader["pressure2"] != DBNull.Value)
                    {
                        channelViewModel.Press2 = new bool?((bool)sqlDataReader["pressure2"]);
                    }
                    if (sqlDataReader["timestamp"] != DBNull.Value)
                    {
                        channelViewModel.Timestamp = new DateTime?((DateTime)sqlDataReader["timestamp"]);
                    }
                    if (sqlDataReader["lastValue"] != DBNull.Value)
                    {
                        channelViewModel.Value = new double?((double)sqlDataReader["lastValue"]);
                    }
                    if (sqlDataReader["indexTimestamp"] != DBNull.Value)
                    {
                        channelViewModel.IndexTimestamp = new DateTime?((DateTime)sqlDataReader["indexTimestamp"]);
                    }
                    if (sqlDataReader["lastIndex"] != DBNull.Value)
                    {
                        channelViewModel.LastIndex = new double?((double)sqlDataReader["lastIndex"]);
                    }
                    channelViewModel.Unit = sqlDataReader["unit"].ToString();
                    channelViewModels.Add(channelViewModel);
                }
                if (channelViewModels.Count == 0)
                {
                    channelViewModels.Add(new ChannelViewModel());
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
           
            return channelViewModels;
        }
    }
}