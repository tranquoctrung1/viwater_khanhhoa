using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;

using Telerik.Web.UI;
using Telerik.Web.UI.GridExcelBuilder;

public partial class Supervisor_Logger_Dma : System.Web.UI.Page
{
    SiteBL _siteBL = new SiteBL();
   

    protected void Page_Load(object sender, EventArgs e)
    {
        RadAjaxManager manage = RadAjaxManager.GetCurrent(Page);
        manage.AjaxRequest += new RadAjaxControl.AjaxRequestDelegate(manage_AjaxRequest);

        manage.AjaxSettings.AddAjaxSetting(manage, cboSites);
        manage.AjaxSettings.AddAjaxSetting(manage, DisplayGroupsDataSource);
        ntf.VisibleOnPageLoad = false;
    }

    private void manage_AjaxRequest(object sender, AjaxRequestEventArgs e)
    {
        switch (e.Argument)
        {
           
            case "winAddDisplayGroup_Close":
                DisplayGroupsDataSource.DataBind();
                cboSites.DataBind();
                break;
            default:
                break;
        }
    }
    protected void grv_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        CultureInfo culture = new CultureInfo("en-GB");
      
    }

    private void SetEmpty()
    {
        grv.DataSource = null;
        grv.DataBind();
    }

    protected void mnuDisplayGroup_ItemClick(object sender, Telerik.Web.UI.RadMenuEventArgs e)
    {
        SetEmpty();
    }

    protected void cboSites_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
       // var site = _siteBL.GetSite(cboSites.SelectedValue);
       
        SetEmpty();
    }

    protected void btnView_Click(object sender, EventArgs e)
    {

        string displayGroup = cboSites.SelectedValue;
        var site = _siteBL.GetSitesByDisplayGroupDma(displayGroup);
      //  var listDailyComplexData = _complexDataHelper.GetDailyComplexData(site.LoggerId, startDate, endDate);
       grv.DataSource = site;
        grv.DataBind();
       // grv.ExportSettings.FileName = site.SiteAliasName + "_" + startDate.ToString("yyyy_MM_dd") + "_" + endDate.ToString("yyyy_MM_dd");
    }
    
    
    protected void cboSites_DataBound(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboSites.SelectedIndex = 0;
        }
    }
}