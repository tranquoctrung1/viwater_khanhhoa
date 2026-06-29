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
    public class GetChannelneController : ApiController
    {
        // GET: GetChannelne
        public IEnumerable<ChannelViewModel> GetChannelne(string loggerId)
        {
            GetChannelneAction action = new GetChannelneAction();

            return action.GetChannelne(loggerId);
        }
    }
}