using PMAC.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Controls_ucMonthlyReportDma : System.Web.UI.UserControl
{
    SiteBL _siteBL = new SiteBL();
   // ReportHelper _reportHelper = new ReportHelper();
    ComplexDataHelper _complex = new ComplexDataHelper();
    ConsumerBL _consumerBL = new ConsumerBL();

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

    //protected void cboSites_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    //{
    //    var site = _siteBL.GetSite(cboSites.SelectedValue);
    //    cboConsumers.SelectedValue = site.ConsumerId;
    //    SetEmpty();
    //}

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
        // var site = _siteBL.GetSite(cboSites.SelectedValue);
        //var consumer = _consumerBL.GetConsumer(cboConsumers.SelectedValue);
        var consumer = cboConsumers.SelectedValue;
       // List<ReportDataViewModel> listReportDataViewModel = _reportHelper.GetMonthyReportDataConsumer(consumer.ConsumerId, startDate, endDate);
        List<DataBilling> listreportmonthlydma = _complex.GetMonthlyOutputDmaBilling(consumer, startDate, endDate);
        grv.DataSource = listreportmonthlydma;
        grv.DataBind();
        // grv.ExportSettings.FileName = site.SiteAliasName + "_" + startDate.ToString("yyyy_MM");
        grv.ExportSettings.FileName = consumer + "_" + startDate.ToString("yyyy_MM");
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            string dateTimeFormat = "MM/yyyy";
            // var site = _siteBL.GetSite(cboSites.SelectedValue);
            var consumer = _consumerBL.GetConsumer(cboConsumers.SelectedValue);
            this.grv.MasterTableView.Caption = consumer.ConsumerId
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
}