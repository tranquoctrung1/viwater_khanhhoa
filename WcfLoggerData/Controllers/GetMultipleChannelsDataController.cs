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
    public class GetMultipleChannelsDataController : ApiController
    {
        // GET: GetMultipleChannelsData
        public IEnumerable<ChannelMultipleDataViewModel> GetMultipleChannelsData(string listChannelId, string start, string end)
        {
            GetMultipleChannelsDataAction action = new GetMultipleChannelsDataAction();

            return action.GetMultipleChannelsData(listChannelId, start, end);
        }
    }
}