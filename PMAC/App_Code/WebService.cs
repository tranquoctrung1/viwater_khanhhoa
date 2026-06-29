using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using PMAC.BLL;


/// <summary>
/// Summary description for WebService
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class WebService : System.Web.Services.WebService {

    public WebService () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string HelloWorld() {
        return "Hello World";
    }
    [WebMethod]
    public List<mySite> GetSites()
    {
        SiteBL _siteBL = new SiteBL();
        List<mySite> list = new List<mySite>();
        var s = _siteBL.GetSites();
       
        foreach (var item in s)
        {
            mySite ms = new mySite();
            ms.SiteName=item.SiteAliasName;
            ms.SiteID = item.SiteId;

            list.Add(ms);
            
        }
        return list;
    }

    public class mySite
    {
        public string SiteID { get; set; }
        public string SiteName { get; set; }
    }
    
}
