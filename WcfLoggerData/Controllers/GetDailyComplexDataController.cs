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
    public class GetDailyComplexDataController : ApiController
    {
        // GET: GetDailyComplexData
        public IEnumerable<ComplexDataViewModelkq> GetDailyComplexData(string loggerID, string startDate, string endDate)
        {
            GetDailyComplexDataAction action = new GetDailyComplexDataAction();

            return action.GetDailyComplexData(loggerID, startDate, endDate);
        }
    }
}