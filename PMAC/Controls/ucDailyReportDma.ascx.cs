using PMAC.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Controls_ucDailyReportDma : System.Web.UI.UserControl
{
    SiteBL _siteBL = new SiteBL();
    //ReportHelper _reportHelper = new ReportHelper();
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
        //var consumer = _consumerBL.GetConsumer(cboConsumers.SelectedValue);
        var codeDma = cboConsumers.SelectedValue;
        List<ReportDailyDma> listdailyreportdma = _complex.GetDailyOutputDma(codeDma, startDate, endDate);
        grv.DataSource = listdailyreportdma;
        grv.DataBind();
        grv.ExportSettings.FileName = codeDma + "_" + startDate.ToString("yyyy_MM_dd");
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