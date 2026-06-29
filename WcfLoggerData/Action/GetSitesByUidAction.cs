using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetSitesByUidAction
    {
        public IEnumerable<SiteViewModel> GetSitesByUid(string uid)
        {
            string item = "";
            string str = "";
            string item1 = "";

            Connect connect = new Connect();

            try
            {
                string str1 = string.Concat("select top 1 [consumerId],[staffId],[role] from [t_users] where [username]='", uid, "'");
                connect.Connected();
                SqlDataReader sqlDataReader = connect.Select(str1);
                while (sqlDataReader.Read())
                {
                    item = (string)sqlDataReader["role"];
                    str = (string)sqlDataReader["consumerId"];
                    item1 = (string)sqlDataReader["staffId"];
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

            List<SiteViewModel> siteViewModels = new List<SiteViewModel>();


            connect = new Connect();

            try
            {
                string str2 = "";
                string str3 = item;
                string str4 = str3;
                if (str3 != null)
                {
                    if (str4 == "consumer")
                    {
                        str2 = string.Concat("select [siteId],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY], [availability] from [t_sites] where [consumerId]='", str, "' order by [displayGroup],[location]");
                        goto Label0;
                    }
                    else if (str4 == "staff")
                    {
                        str2 = string.Concat("select [siteId],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY], [availability] from [t_sites] where [staffs] like '%", item1, "%' order by [displayGroup],[location]");
                        goto Label0;
                    }
                    else
                    {
                        if (str4 != "admin")
                        {
                            goto Label2;
                        }
                        str2 = "select [siteId],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY], [availability] from [t_sites] order by [displayGroup],[location]";
                        goto Label0;
                    }
                }
            Label2:
                str2 = "select [siteId],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY], [availability] from [t_sites] order by [displayGroup],[location]";
            Label0:
                connect.Connected();
                SqlDataReader sqlDataReader1 = connect.Select(str2);
                while (sqlDataReader1.Read())
                {
                    SiteViewModel siteViewModel = new SiteViewModel()
                    {
                        SiteId = (string)sqlDataReader1["siteId"],
                        DisplayGroup = sqlDataReader1["displayGroup"].ToString(),
                        Location = sqlDataReader1["location"].ToString(),
                        LoggerId = sqlDataReader1["loggerId"].ToString(),
                        Availability = sqlDataReader1["availability"].ToString()
                };
                    if (sqlDataReader1["latitude"] != DBNull.Value)
                    {
                        siteViewModel.Latitude = new double?((double)sqlDataReader1["latitude"]);
                    }
                    if (sqlDataReader1["longitude"] != DBNull.Value)
                    {
                        siteViewModel.Longitude = new double?((double)sqlDataReader1["longitude"]);
                    }
                    if (sqlDataReader1["labelAnchorX"] != DBNull.Value)
                    {
                        siteViewModel.LabelAnchorX = new int?((int)sqlDataReader1["labelAnchorX"]);
                    }
                    if (sqlDataReader1["labelAnchorY"] != DBNull.Value)
                    {
                        siteViewModel.LabelAnchorY = new int?((int)sqlDataReader1["labelAnchorY"]);
                    }
                    siteViewModels.Add(siteViewModel);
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

            return siteViewModels.Where<SiteViewModel>((SiteViewModel i) => {
                if (i.LoggerId != null)
                {
                    return true;
                }
                return i.LoggerId != "";
            }).ToList<SiteViewModel>();
        }
    }
}