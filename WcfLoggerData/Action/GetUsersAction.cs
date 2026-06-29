using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using WcfLoggerData.ConnectDB;
using WcfLoggerData.Models;

namespace WcfLoggerData.Action
{
    public class GetUsersAction
    {
        public IEnumerable<UserViewModel> GetUsers()
        {
            List<UserViewModel> userViewModels = new List<UserViewModel>();

            Connect connect = new Connect();

            try
            {
                string sqlQuery = "select [username] from [t_users]";

                connect.Connected();
                SqlDataReader sqlDataReader = connect.Select(sqlQuery);
                while (sqlDataReader.Read())
                {
                    UserViewModel userViewModel = new UserViewModel()
                    {
                        Username = (string)sqlDataReader["username"]
                    };
                    userViewModels.Add(userViewModel);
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

            return userViewModels.ToList<UserViewModel>();
        }
    }
}