using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;

using Telerik.Web.UI;
public partial class Controls_ucMonthlyReport_rev1 : System.Web.UI.UserControl
{
    SiteBL _siteBL = new SiteBL();
    ComplexDataHelper _complexDataHelper = new ComplexDataHelper();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }
    protected void grv_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        CultureInfo culture = new CultureInfo("en-GB");
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            HyperLink lnkChart = (HyperLink)e.Item.FindControl("lnkChart");
            lnkChart.Attributes["href"] = "#";
            lnkChart.Attributes["onclick"] = String.Format("return ShowChartFormMonthy('{0}','{1}','{2}','{3}');",
                e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["SiteId"],
                DateTime.Parse(dataItem["Time"].Text, culture).ToOADate().ToString().Replace('.', '-'), HttpContext.Current.User.Identity.Name, e.Item.ItemIndex);
        }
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

        grv.DataSource = GetData();
        grv.DataBind();
        grv.ExportSettings.FileName = "Monthly_" + startDate.ToString("yyyy_MM");
    }

    public IList<ComplexDataViewModel> GetData()
    {
        if (myStart.SelectedDate != null && myEnd.SelectedDate != null)
        {
            DateTime startDate = (DateTime)myStart.SelectedDate;
            DateTime endDate = (DateTime)myEnd.SelectedDate;
            startDate = DateTime.Parse(startDate.ToString("yyyy-MM"));
            endDate = DateTime.Parse(endDate.ToString("yyyy-MM"));

            List<string> loggerIds = new List<string>();
            foreach (RadListBoxItem item in listBoxSelectedSites.Items)
            {
                loggerIds.Add(_siteBL.GetSite(item.Value).LoggerId);
            }
            var listMonthlyComplexData = _complexDataHelper.GetMonthlyComplexData_Multiple(loggerIds, startDate, endDate);
            return listMonthlyComplexData;
        }
        else return null;
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {

        string dateTimeFormat = "MM/yyyy";
        //var site = _siteBL.GetSite(cboSites.SelectedValue);

        DateTime? startDate = myStart.SelectedDate;
        DateTime? endDate = myEnd.SelectedDate;
        string caption = "";
        if (startDate != null && endDate != null)
        {
            string strStartDate = ((DateTime)startDate).ToString(dateTimeFormat);
            string strEndDate = ((DateTime)endDate).ToString(dateTimeFormat);

            caption = "Monthly_"
            + " Từ tháng " + strStartDate
            + " đến tháng " + strEndDate;
        }
        else
        {
            caption = "Monthly_";
        }

        this.grv.MasterTableView.Caption = caption;

        this.grv.MasterTableView.GetColumn("lnkColumns").Display = false;
        this.grv.GridLines = GridLines.Both;
        this.grv.BorderStyle = BorderStyle.Solid;


        try
        {
            grv.MasterTableView.ExportToExcel();
        }
        catch (Exception ex)
        {

            throw ex;
        }

    }

    protected void grv_NeedDataSource(object sender, GridNeedDataSourceEventArgs e)
    {
        grv.DataSource = GetData();
    }

    protected void grv_SortCommand(object sender, GridSortCommandEventArgs e)
    {
        grv.DataSource = GetData();
    }
}