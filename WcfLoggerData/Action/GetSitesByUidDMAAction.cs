using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetSitesByUidDMAAction
    {
        public IEnumerable<SiteViewModel> GetSitesByUidDMA(string uid)
        {
            string role = "";
            string consumer = "";
            string staff = "";

            Connect connect = new Connect();

            

            try
            {
                string cmdText = "select top 1 [consumerId],[staffId],[role] from [t_users] where [username]='" + uid + "'";
                connect.Connected();

                SqlDataReader rd = connect.Select(cmdText);
                while (rd.Read())
                {
                    role = (string)rd["role"];
                    consumer = (string)rd["consumerId"];
                    staff = (string)rd["staffId"];
                }

            }
            catch(SqlException ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }

            List<SiteViewModel> lst = new List<SiteViewModel>();

            try 
            {
                string cmdText = "";
                switch (role)
                {
                    case "consumer":
                        cmdText = "select [siteId],[baseLine],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY] from [t_sites] where [consumerId]='" + consumer + "' and [displayGroup] ='DMA' order by [displayGroup],[location]";
                        break;
                    case "staff":
                        cmdText = "select [siteId],[baseLine],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY] from [t_sites] where [staffs] like '%" + staff + "%' and [displayGroup] ='DMA' order by [displayGroup],[location]";
                        break;
                    case "admin":
                        cmdText = "select [siteId],[baseLine],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY] from [t_sites] where [displayGroup] ='DMA' order by [displayGroup],[location]";
                        break;
                    default:
                        cmdText = "select [siteId],[baseLine],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY] from [t_sites] where [displayGroup] ='DMA' order by [displayGroup],[location]";
                        break;
                }

                connect.Connected();

                SqlDataReader rd = connect.Select(cmdText);
                while (rd.Read())
                {
                    SiteViewModel s = new SiteViewModel();

                    s.SiteId = (string)rd["siteId"];
                    if (rd["baseLine"] != DBNull.Value)
                        s.BaseLine = (double)rd["baseLine"];
                    s.DisplayGroup = rd["displayGroup"].ToString();
                    s.Location = rd["location"].ToString();
                    s.LoggerId = rd["loggerId"].ToString();
                    if (rd["latitude"] != DBNull.Value)
                        s.Latitude = (double)rd["latitude"];
                    if (rd["longitude"] != DBNull.Value)
                        s.Longitude = (double)rd["longitude"];
                    if (rd["labelAnchorX"] != DBNull.Value)
                        s.LabelAnchorX = (int)rd["labelAnchorX"];
                    if (rd["labelAnchorY"] != DBNull.Value)
                        s.LabelAnchorY = (int)rd["labelAnchorY"];
                    lst.Add(s);
                }

            }
            catch(SqlException ex)
            {

            }
            finally
            {
                connect.DisConnected();
            }

            return lst.Where(i => (i.LoggerId != null) || (i.LoggerId != "")).ToList();
        }
    }
}