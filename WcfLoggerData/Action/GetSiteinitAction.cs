using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetSiteinitAction
    {
        public ValueSiteInit GetSiteinit(string username)
        {
            ValueSiteInit siteInit = new ValueSiteInit();
            Connect connect = new Connect();

            try
            {
                string store = "GetSiteInit";
                connect.Connected();
                SqlCommand cmd = connect.ExcuteStoreProceduce(store);

                cmd.Parameters.Add(new SqlParameter("username", username));


                SqlDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    if (rd["ChannelName"] != DBNull.Value)
                    {
                        siteInit.NamePath = (string)rd["ChannelName"];
                    }
                    if (rd["LoggerId"] != DBNull.Value)
                    {
                        siteInit.LoggerId = (string)rd["LoggerId"];
                    }
                    if (rd["ChannelId"] != DBNull.Value)
                    {
                        siteInit.ChannelId = (string)rd["ChannelId"];
                    }
                    if (rd["Unit"] != DBNull.Value)
                    {
                        siteInit.Unit = (string)rd["Unit"];
                    }
                    if (rd["LastValue"] != DBNull.Value)
                    {
                        siteInit.Lastvalue = (double)rd["LastValue"];
                    }
                    if (rd["basemax"] != DBNull.Value)
                    {
                        siteInit.BaseMax = (double)rd["basemax"];
                    }
                    if (rd["basemin"] != DBNull.Value)
                    {
                        siteInit.BaseMin = (double)rd["basemin"];
                    }
                    if (rd["Longitude"] != DBNull.Value)
                    {
                        siteInit.Log = (double)rd["Longitude"];
                    }
                    if (rd["Latitude"] != DBNull.Value)
                    {
                        siteInit.Lat = (double)rd["Latitude"];
                    }

                }
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }

            return siteInit;
        }
    }
}