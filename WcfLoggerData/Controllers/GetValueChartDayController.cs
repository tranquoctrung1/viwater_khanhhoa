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
    public class GetValueChartDayController : ApiController
    {
        public IEnumerable<ValueChartDay> GetValueChartDay( string channelId, string date)
        {
            int index = 0;
            double totalMoney = 0;

            GetValueChartDayAction action = new GetValueChartDayAction();
            return action.GetValueChartDay(index, totalMoney, channelId, date);
        }
    }
}