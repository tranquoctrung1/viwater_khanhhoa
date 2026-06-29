using PMAC.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Supervisor_Report_ReportSumCompanyView : System.Web.UI.Page
{
    private string _urlReportHorizontal = @"App_Data\reports\sum_company_horizontal_month.rdlc";
    private string _urlReportVertical = @"App_Data\reports\sum_rou_vertical.rdlc";
    
    ComplexDataHelper _complexDataBL = new ComplexDataHelper();
    protected void Page_Load(object sender, EventArgs e)
    {


       // win.VisibleOnPageLoad = false;
        ntf.VisibleOnPageLoad = false;
        if (!IsPostBack)
        {
            myStart.Focus();
        }
    }
    protected void btnOutput_Click(object sender, EventArgs e)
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
        DateTime start = (DateTime)myStart.SelectedDate;
        DateTime end = (DateTime)myEnd.SelectedDate;
        start = DateTime.Parse(start.ToString("yyyy-MM"));
        end = DateTime.Parse(end.ToString("yyyy-MM"));
        List<ReportDailyDataModel> list = _complexDataBL.GetSumMonthOutputByCompany(start, end);
        if (rdoHorizontal.Checked || (!rdoHorizontal.Checked && !rdoVertical.Checked))
        {
            rpt.LocalReport.ReportPath = _urlReportHorizontal;
        }
        else if (rdoVertical.Checked)
        {
            rpt.LocalReport.ReportPath = _urlReportVertical;
        }
        Microsoft.Reporting.WebForms.ReportParameterCollection parms = new Microsoft.Reporting.WebForms.ReportParameterCollection();
        parms.Add(new Microsoft.Reporting.WebForms.ReportParameter("Start", start.ToString()));
        parms.Add(new Microsoft.Reporting.WebForms.ReportParameter("End", end.ToString()));
        // parms.Add(new Microsoft.Reporting.WebForms.ReportParameter("Company", company));
        rpt.LocalReport.SetParameters(parms);
        rpt.LocalReport.DataSources.Clear();
        rpt.LocalReport.DataSources.Add(new Microsoft.Reporting.WebForms.ReportDataSource("DataSet1", list));
        rpt.LocalReport.DisplayName = "tong_san_luong_cong_ty_ky_" + end.Month.ToString() + "_" + end.Year.ToString();
        rpt.LocalReport.Refresh();
       // win.VisibleOnPageLoad = true;
    }
}