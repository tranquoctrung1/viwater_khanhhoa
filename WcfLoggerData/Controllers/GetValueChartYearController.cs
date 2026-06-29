using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Mvc;
using WcfLoggerData.Action;
using WcfLoggerData.Models;

namespace WcfLoggerData.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class GetValueChartYearController : ApiController
    {
      public IEnumerable<ValueChartMonth> GetValueChartYear(string channelId, string date)
        {
            int index = 0;
            double totalMoney = 0;

            GetValueChartYearAction action = new GetValueChartYearAction();
            return action.GetValueChartYear(index, totalMoney, channelId, date);
        }

    }
}