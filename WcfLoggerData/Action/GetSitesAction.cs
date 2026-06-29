using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetSitesAction
    {
        public IEnumerable<SiteViewModel> GetSites()
        {
            List<SiteViewModel> siteViewModels = new List<SiteViewModel>();

            Connect connect = new Connect();

            try
            {
                string sqlQuery = "select [siteId],[location],[loggerId],[displayGroup],[latitude],[longitude],[labelAnchorX],[labelAnchorY] from [t_sites] order by [displayGroup],[location]";

                connect.Connected();
                SqlDataReader sqlDataReader = connect.Select(sqlQuery);
                while (sqlDataReader.Read())
                {
                    SiteViewModel siteViewModel = new SiteViewModel()
                    {
                        SiteId = (string)sqlDataReader["siteId"],
                        DisplayGroup = sqlDataReader["displayGroup"].ToString(),
                        Location = sqlDataReader["location"].ToString(),
                        LoggerId = sqlDataReader["loggerId"].ToString()
                    };
                    if (sqlDataReader["latitude"] != DBNull.Value)
                    {
                        siteViewModel.Latitude = new double?((double)sqlDataReader["latitude"]);
                    }
                    if (sqlDataReader["longitude"] != DBNull.Value)
                    {
                        siteViewModel.Longitude = new double?((double)sqlDataReader["longitude"]);
                    }
                    if (sqlDataReader["labelAnchorX"] != DBNull.Value)
                    {
                        siteViewModel.LabelAnchorX = new int?((int)sqlDataReader["labelAnchorX"]);
                    }
                    if (sqlDataReader["labelAnchorY"] != DBNull.Value)
                    {
                        siteViewModel.LabelAnchorY = new int?((int)sqlDataReader["labelAnchorY"]);
                    }
                    siteViewModels.Add(siteViewModel);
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

            return siteViewModels.Where<SiteViewModel>((SiteViewModel i) => {
                if (i.LoggerId == null)
                {
                    return false;
                }
                return i.LoggerId != "";
            }).ToList<SiteViewModel>();
        }

    }
}