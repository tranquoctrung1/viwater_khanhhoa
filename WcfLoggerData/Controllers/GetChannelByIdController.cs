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
    public class GetChannelByIdController : ApiController
    {
        // GET: GetChannelById
        public IEnumerable<ChannelViewModel> GetChannelById(string id)
        {
            GetChannelByIdAction action = new GetChannelByIdAction();
            return action.GetChannelById(id);
        }
    }
}