using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetAlarmsAction
    {
        public IEnumerable<AlarmViewModel> GetAlarms()
        {
            List<AlarmViewModel> lst = new List<AlarmViewModel>();

            string connectionString = @"Provider=Microsoft.Jet.OLEDB.4.0; Data Source=C:\PMAC\PMACSITE.MDB";

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                string cmdText = "select [AlarmTme],[Descript],[EntryTme],[Id],[Priority],[SiteName] from [ALARMLOG] order by [AlarmTme] desc";
                OleDbCommand cmd = new OleDbCommand(cmdText, connection);

                connection.Open();

                OleDbDataReader rd = cmd.ExecuteReader();
                while (rd.Read())
                {
                    AlarmViewModel a = new AlarmViewModel();
                    a.AlarmTme = rd["AlarmTme"].ToString();
                    a.Descript = rd["Descript"].ToString();
                    a.EntryTme = rd["EntryTme"].ToString();
                    a.Id = rd["Id"].ToString();
                    a.Priority = rd["Priority"].ToString();
                    a.SiteName = rd["SiteName"].ToString();
                    lst.Add(a);
                }

                connection.Close();
            }

            return lst;
        }
    }
}