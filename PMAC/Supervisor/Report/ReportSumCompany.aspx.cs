using PMAC.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Supervisor_Report_ReportSumCompany : System.Web.UI.Page
{
    SiteBL _siteBL = new SiteBL();
   // ReportHelper _reportHelper = new ReportHelper();
    ComplexDataHelper _complex = new ComplexDataHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }

    private void SetEmpty()
    {
        grv.DataSource = null;
        grv.DataBind();
    }

    
  

    protected void btnView_Click(object sender, EventArgs e)
    {
        if (myStart.SelectedDate == null)
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa nhập ngày bắt đầu.";
            myStart.Focus();
            return;
        }
        if (myEnd.SelectedDate == null)
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa nhập ngày kết thúc.";
            myEnd.Focus();
            return;
        }
        DateTime startDate = (DateTime)myStart.SelectedDate;
        DateTime endDate = (DateTime)myEnd.SelectedDate;
        startDate = DateTime.Parse(startDate.ToString("yyyy-MM"));
        endDate = DateTime.Parse(endDate.ToString("yyyy-MM"));
        //var site = _siteBL.GetSite(cboSites.SelectedValue);
        List<DataBilling> listReportDataViewModel = _complex.GetSumMonthCompanyBilling(startDate, endDate);
        grv.DataSource = listReportDataViewModel;
        grv.DataBind();
        grv.ExportSettings.FileName = "Sản lượng nhà máy _" + startDate.ToString("yyyy_MM");
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            string dateTimeFormat = "MM/yyyy";
          //  var site = _siteBL.GetSite(cboSites.SelectedValue);
           // this.grv.MasterTableView.Caption = site.SiteAliasName
            this.grv.MasterTableView.Caption = "Tổng sản lượng"
                + " Từ tháng " + ((DateTime)myStart.SelectedDate).ToString(dateTimeFormat)
                + " đến tháng " + ((DateTime)myEnd.SelectedDate).ToString(dateTimeFormat);

            this.grv.MasterTableView.BorderStyle = BorderStyle.Solid;
            this.grv.GridLines = GridLines.Both;
            grv.MasterTableView.ExportToExcel();
        }
        catch (Exception ex)
        {

            //throw;
        }
    }
    protected void cboSites_DataBound(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            myStart.Focus();
           
        }
    }
}