using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Consumer_Logger_MapJS_DMA : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var name = (HttpContext.Current.User != null && HttpContext.Current.User.Identity != null)
            ? HttpContext.Current.User.Identity.Name
            : string.Empty;
        litUsername.Text = HttpUtility.JavaScriptStringEncode(name ?? string.Empty);
    }
}