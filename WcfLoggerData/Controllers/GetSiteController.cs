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
    public class GetSiteController : ApiController
    {
        // GET: GetSite
        public IEnumerable<SiteViewModel> GetSite(string id)
        {
            GetSiteAction action = new GetSiteAction();

            return action.GetSite(id);
        }
    }
}