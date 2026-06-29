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
    public class GetValueChartMonthController : ApiController
    {
        public IEnumerable<ValueChartMonth> GetValueChartMonth( string channelId, string date)
        {
            int index = 0;
            double totalMoney = 0;

            GetValueChartMonthAction action = new GetValueChartMonthAction();

            return action.GetValueChartMonth(index, totalMoney, channelId, date);
        }
    }
}