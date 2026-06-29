using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;

using Telerik.Web.UI;

public partial class Supervisor_Report_ReportDma : System.Web.UI.Page
{
    SiteBL _siteBL = new SiteBL();
    ReportHelper _reportHelper = new ReportHelper();
    ComplexDataHelper _complexheplper = new ComplexDataHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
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
        //cboConsumers.SelectedValue = site.ConsumerId;
        
        SetEmpty();
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
       
       
        var codedma = cboSites.SelectedValue.TrimEnd();
      
       IEnumerable<t_chu_ky_dma> list = _siteBL.GetChukyGroupDma(codedma);

       grv.DataSource = list;
       
        grv.DataBind();
        grv.ExportSettings.FileName = codedma;
    }

   

    protected void btnExport_Click(object sender, EventArgs e)
    {
       
        var codedma = cboSites.SelectedValue.TrimEnd();
       
       
         string   caption = codedma;
       
        this.grv.MasterTableView.Caption = caption;

        this.grv.MasterTableView.BorderStyle = BorderStyle.Solid;
        this.grv.GridLines = GridLines.Both;
        try
        {

            grv.MasterTableView.ExportToExcel();
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }

    protected void cboSites_DataBound(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboSites.SelectedIndex = 0;
        }
    }
}