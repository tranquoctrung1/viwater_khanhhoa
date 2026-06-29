using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;
using Microsoft.Reporting.WebForms;

public partial class Supervisor_Report_HistorianData : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rpt.Visible = false;
        }
    }
    protected void btnView_Click(object sender, EventArgs e)
    {
        if (dtStart.SelectedDate == null || dtEnd.SelectedDate == null || RadTextBox1.Text == null )
        {
            return;
        }

        LoggerDataHelper helper = new LoggerDataHelper();
        rpt.Visible = true;
        var dtFormat = "dd-MM-yyyy HH:mm";
        var start = (DateTime)dtStart.SelectedDate;
        var end = (DateTime)dtEnd.SelectedDate;
        string nhap = RadTextBox1.Text;
      
        List<LoggerDataViewModel2> data = helper.GetAllComplexLoggerData2(nhap,start, end).ToList();
        //List<LoggerDataViewModel2> data = helper.GetAllComplexLoggerData(start, end).ToList();
        ReportDataSource reportDataSource = new ReportDataSource();
        reportDataSource.Name = "DataSet1";
        reportDataSource.Value = data;
        ReportParameterCollection parms = new ReportParameterCollection();
        parms.Add(new ReportParameter("Start", start.ToString(dtFormat)));
        parms.Add(new ReportParameter("End", end.ToString(dtFormat)));

        rpt.LocalReport.DataSources.Clear();
        rpt.LocalReport.DataSources.Add(reportDataSource);
        rpt.LocalReport.SetParameters(parms);
        rpt.LocalReport.Refresh();

        rpt.LocalReport.DisplayName = "ReportAll" +
            start.ToString("yyyyMMddHHmm") +
            "To" +
            end.ToString("yyyyMMddHHmm");
        rpt.Attributes["class"] = "show";
    }
}