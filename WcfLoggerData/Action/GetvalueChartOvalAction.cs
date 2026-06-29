using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetvalueChartOvalAction
    {
        public ValueDataChartOval GetvalueChartOval(string channelId)
        {
            ValueDataChartOval lst = new ValueDataChartOval();
            Connect connect = new Connect();
            try 
            {
                string cmdText = "select * from t_Channel_Configurations where [ChannelId]='" + channelId + "'";
                connect.Connected();

                SqlDataReader rd = connect.Select(cmdText);

                while (rd.Read())
                {
                    if (rd["ChannelName"] != DBNull.Value)
                    {
                        lst.NamePath = (string)rd["ChannelName"];
                    }
                    if (rd["Unit"] != DBNull.Value)
                    {
                        lst.Unit = (string)rd["Unit"];
                    }
                    if (rd["LastValue"] != DBNull.Value)
                    {
                        lst.Lastvalue = (double)rd["LastValue"];
                    }
                    if (rd["basemax"] != DBNull.Value)
                    {
                        lst.BaseMax = (double)rd["basemax"];
                    }
                    if (rd["basemin"] != DBNull.Value)
                    {
                        lst.BaseMin = (double)rd["basemin"];
                    }

                }

            }
            catch(SqlException ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }

            return lst;
        }
    }
}