using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Supervisor_Logger_MapJS_rev1 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Render the current username so the SignalR client can request its
        // role-filtered payload from MapHub.
        var name = (HttpContext.Current.User != null && HttpContext.Current.User.Identity != null)
            ? HttpContext.Current.User.Identity.Name
            : string.Empty;
        litUsername.Text = HttpUtility.JavaScriptStringEncode(name ?? string.Empty);
    }
}