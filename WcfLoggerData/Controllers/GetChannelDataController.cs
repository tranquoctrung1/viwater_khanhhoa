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
    public class GetChannelDataController : ApiController
    {
        // GET: GetChannelData
        public IEnumerable<ChannelDataViewModel> GetChannelData(string channelId, string start, string end)
        {
            GetChannelDataAcion action = new GetChannelDataAcion();

            return action.GetChannelData(channelId, start, end);  
        }
    }
}