using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;

using Telerik.Web.UI;

public partial class Supervisor_Report_MontlyDma : System.Web.UI.Page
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
       // startDate = DateTime.Parse(startDate.ToString("yyyy-MM"));
        //endDate = DateTime.Parse(endDate.ToString("yyyy-MM"));
       // var site = _siteBL.GetSite(cboSites.SelectedValue);
        var codedma = cboSites.SelectedValue;
       // List<ReportDataViewModel> listReportDataViewModel = _reportHelper.GetMonthyReportDataDma(codedma, startDate, endDate);
        List<ComplexDataViewModel> listReportDataViewModel = _complexheplper.GetDailyComplexDataDma(codedma, startDate, endDate);
        //var a = listReportDataViewModel.Sum(d => d.Output);
        grv.DataSource = listReportDataViewModel;
        grv.DataBind();
        grv.ExportSettings.FileName = codedma + "_" + startDate.ToString("yyyy_MM");
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        string dateTimeFormat = "MM/yyyy";
        var codedma = cboSites.SelectedValue;
        DateTime? startDate = myStart.SelectedDate;
        DateTime? endDate = myEnd.SelectedDate;
        string caption = "";
        if (startDate != null && endDate != null)
        {
            string strStartDate = ((DateTime)startDate).ToString(dateTimeFormat);
            string strEndDate = ((DateTime)endDate).ToString(dateTimeFormat);
            caption = codedma
                + " Từ tháng " + strStartDate
                + " đến tháng " + strEndDate;
        }
        else
        {
            caption = codedma;
        }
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