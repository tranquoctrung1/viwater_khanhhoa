using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetChannelsAction
    {
        public IEnumerable<ChannelViewModel> GetChannels(string loggerId)
        {
            List<ChannelViewModel> channelViewModels = new List<ChannelViewModel>();

            Connect connect = new Connect();

            try
            {
                string str = string.Concat("select s.[siteId], c.[channelId],c.[channelName],c.[pressure1],c.[pressure2],c.[ForwardFlow],c.[timestamp],c.[lastValue],c.[unit],c.[indexTimestamp],c.[lastIndex], c.[DisplayOnLabel] from [t_channel_configurations] c join t_Sites s on s.LoggerId = c.LoggerId  where c.[loggerId]='", loggerId, "' order by [channelName]");
                connect.Connected();

                SqlDataReader sqlDataReader = connect.Select(str);

                while (sqlDataReader.Read())
                {
                    ChannelViewModel channelViewModel = new ChannelViewModel()
                    {
                        ChannelId = (string)sqlDataReader["channelId"],
                        ChannelName = (string)sqlDataReader["channelName"],
                        SiteId = (string)sqlDataReader["siteId"]
                    };
                    if (sqlDataReader["pressure1"] != DBNull.Value)
                    {
                        channelViewModel.Press1 = new bool?((bool)sqlDataReader["pressure1"]);
                    }
                    if (sqlDataReader["pressure2"] != DBNull.Value)
                    {
                        channelViewModel.Press2 = new bool?((bool)sqlDataReader["pressure2"]);
                    }
                    if (sqlDataReader["ForwardFlow"] != DBNull.Value)
                    {
                        channelViewModel.Flow = new bool?((bool)sqlDataReader["ForwardFlow"]);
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
                    if(sqlDataReader["DisplayOnLabel"] != DBNull.Value)
                    {
                        channelViewModel.DisplayOnLabel = bool.Parse(sqlDataReader["DisplayOnLabel"].ToString());
                    }
                    channelViewModels.Add(channelViewModel);
                }
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                connect.DisConnected();
            }


          
            int item = 60;
            double num = 0.3;

            connect = new Connect();

            try
            {
                string str1 = string.Concat("select top 1 [setDelayTime],[setDiffValue] from [t_sites] where [loggerId]='", loggerId, "'");
                connect.Connected();
                SqlDataReader sqlDataReader1 = connect.Select(str1);
                while (sqlDataReader1.Read())
                {
                    if (sqlDataReader1["setDelayTime"] != DBNull.Value)
                    {
                        item = (int)sqlDataReader1["setDelayTime"];
                    }
                    if (sqlDataReader1["setDiffValue"] == DBNull.Value)
                    {
                        continue;
                    }
                    num = (double)sqlDataReader1["setDiffValue"];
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

            foreach (ChannelViewModel channelViewModel1 in channelViewModels)
            {
                bool? press1 = channelViewModel1.Press1;
                if ((!press1.GetValueOrDefault() ? true : !press1.HasValue))
                {
                    bool? press2 = channelViewModel1.Press2;
                    if ((!press2.GetValueOrDefault() ? true : !press2.HasValue))
                    {
                        continue;
                    }
                }
                channelViewModel1.Status = 1;
                if (channelViewModel1.Timestamp.HasValue && (DateTime.Now - channelViewModel1.Timestamp.Value).TotalMinutes >= (double)item)
                {
                    channelViewModel1.Status = 2;
                    channelViewModel1.Status2 = true;
                }
                if (channelViewModel1.Timestamp.HasValue && channelViewModel1.Value.HasValue)
                {
                    double? nullable = null;

                    connect = new Connect();

                    try
                    {
                        string[] channelId = new string[] { "select [value] from [t_Data_Logger_", channelViewModel1.ChannelId, "] where [Timestamp]='", null, null };
                        DateTime dateTime = channelViewModel1.Timestamp.Value.AddDays(-1);
                        channelId[3] = dateTime.ToString("yyyy-MM-dd HH:mm");
                        channelId[4] = "'";

                        connect.Connected();

                       
                        SqlDataReader sqlDataReader2 = connect.Select(string.Concat(channelId));
                        while (sqlDataReader2.Read())
                        {
                            if (sqlDataReader2["Value"] == DBNull.Value)
                            {
                                continue;
                            }
                            nullable = new double?((double)sqlDataReader2["Value"]);
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        connect.DisConnected();
                    }

                    if (nullable.HasValue && ((double)nullable.Value <= (double)channelViewModel1.Value.Value * (1 - num) || (double)nullable.Value >= (double)channelViewModel1.Value.Value * (1 + num)))
                    {
                        channelViewModel1.Status = 3;
                        channelViewModel1.Status3 = true;
                    }
                }
                double? value = channelViewModel1.Value;
                if (((double)value.GetValueOrDefault() > 0 ? false : value.HasValue) || !channelViewModel1.Value.HasValue)
                {
                    channelViewModel1.Status = 4;
                    channelViewModel1.Status4 = true;
                }
                if (channelViewModel1.Status == 1)
                {
                    continue;
                }
                channelViewModel1.Status1 = false;
            }
            if (channelViewModels.Count == 0)
            {
                channelViewModels.Add(new ChannelViewModel());
            }
            return channelViewModels;
        }
    }
}