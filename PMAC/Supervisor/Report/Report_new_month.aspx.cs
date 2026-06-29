using PMAC.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


public partial class Supervisor_Report_Report_new_month : System.Web.UI.Page
{
    private string _urlReportHorizontal = @"App_Data\reports\rou_horizontal_month.rdlc";
    private string _urlReportVertical = @"App_Data\reports\rou_horizontal_month.rdlc";
    private string _msgEmptyCompany = "Chưa nhập DMA.";
    ComplexDataHelper _complexDataBL = new ComplexDataHelper();
    protected void Page_Load(object sender, EventArgs e)
    {


        //win.VisibleOnPageLoad = false;
        ntf.VisibleOnPageLoad = false;
        if (!IsPostBack)
        {
            cboCompanies.Focus();
        }
    }
    protected void btnOutput_Click(object sender, EventArgs e)
    {

        if (string.IsNullOrEmpty(cboCompanies.Text))
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = _msgEmptyCompany;
            cboCompanies.Focus();
            return;
        }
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
        string company = cboCompanies.SelectedValue;
        List<ReportDailyDataModel> list = _complexDataBL.GetMonthOutputByCompany_multipe2(company, start, end);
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
        parms.Add(new Microsoft.Reporting.WebForms.ReportParameter("Company", company));
        rpt.LocalReport.SetParameters(parms);
        rpt.LocalReport.DataSources.Clear();
        rpt.LocalReport.DataSources.Add(new Microsoft.Reporting.WebForms.ReportDataSource("DataSet1", list));
        rpt.LocalReport.DisplayName = "_san_luong_diem_lap_dat_" + company + "_quan_ly_ky_" + end.Month.ToString() + "_" + end.Year.ToString();
        rpt.LocalReport.Refresh();
       // win.VisibleOnPageLoad = true;
    }
}