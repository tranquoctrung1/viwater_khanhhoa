using PMAC.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;

public partial class Supervisor_Logger_MapJS : System.Web.UI.Page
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

        //SortCollection(trvSites.Nodes);
        //foreach (RadTreeNode item in trvSites.GetAllNodes())
        //{
        //    if (item.Nodes.Count > 0)
        //    {
        //        SortCollection(item.Nodes);
        //    }
        //}
       
    }

    protected void SortCollection(RadTreeNodeCollection nodes)
    {
        for (int i = 0; i < nodes.Count; i++)
        {
            for (int j = i; j < nodes.Count; j++)
            {
                if (nodes[i].Text.CompareTo(nodes[j].Text) > 0)
                {
                    string swap = nodes[i].Text;
                    nodes[i].Text = nodes[j].Text;
                    nodes[j].Text = swap;
                }
            }
        }
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        //TextBox1.Text = DateTime.Now.ToString();
    }
}