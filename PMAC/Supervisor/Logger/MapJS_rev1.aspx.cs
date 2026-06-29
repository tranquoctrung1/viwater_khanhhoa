using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;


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

        RadAjaxManager manage = RadAjaxManager.GetCurrent(Page);
        manage.AjaxRequest += new RadAjaxControl.AjaxRequestDelegate(manage_AjaxRequest);
    }
    void manage_AjaxRequest(object sender, AjaxRequestEventArgs e)
    {

        switch (e.Argument)
        {
           
            case "winAddMenuRoot_Close":
                Page.Response.Redirect(Page.Request.Url.ToString(), true);
                break;
            
            default:
                break;
        }
        // throw new NotImplementedException();
    }
    protected void RadTreeView1_PreRender(object sender, EventArgs e)

    {
        foreach (RadTreeNode node in radTreeViewSite.Nodes)
        {
            if (node.Text == "Q4")
            {
                node.ForeColor = System.Drawing.Color.Green;
            }
            if (node.Text == "Q7")
            {
                node.ForeColor = System.Drawing.Color.Blue;
            }
        }
    }
}