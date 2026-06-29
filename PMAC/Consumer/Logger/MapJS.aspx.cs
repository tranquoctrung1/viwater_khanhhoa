using PMAC.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class Consumer_Logger_MapJS : System.Web.UI.Page
{
    UserBL _userBL = new UserBL();
    SiteBL _siteBL = new SiteBL();

    protected void Page_Load(object sender, EventArgs e)
    {

        if (HttpContext.Current.User.Identity.IsAuthenticated)
        {
            t_Users user = new t_Users();
            string username = HttpContext.Current.User.Identity.Name;
            t_Users dbUser = _userBL.GetUser(username);
            user = dbUser;
            user.Active = true;
            string hostName = Dns.GetHostName();
            user.Ip = Dns.GetHostAddresses(hostName).GetValue(0).ToString();
            user.TimeStamp = DateTime.Now;
            _userBL.UpdateUser(user, dbUser);
        }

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