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
    public class GetSitesController : ApiController
    {
        // GET: GetSites
        public IEnumerable<SiteViewModel> GetSites()
        {
            GetSitesAction action = new GetSitesAction();

            return action.GetSites();
        }
    }
}