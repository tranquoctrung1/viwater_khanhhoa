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

public partial class Controls_ucDailyReport_rev1 : System.Web.UI.UserControl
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
            HyperLink lnkTable = (HyperLink)e.Item.FindControl("lnkTable");
            lnkTable.Attributes["href"] = "#";
            lnkTable.Attributes["onclick"] = String.Format("return ShowTableForm('{0}','{1}','{2}');",
                e.Item.OwnerTableView.DataKeyValues[e.Item.ItemIndex]["SiteId"],
                DateTime.Parse(dataItem["Time"].Text, culture).ToOADate().ToString().Replace('.', '-'), e.Item.ItemIndex);
            HyperLink lnkChart = (HyperLink)e.Item.FindControl("lnkChart");
            lnkChart.Attributes["href"] = "#";
            lnkChart.Attributes["onclick"] = String.Format("return ShowChartFormDaily('{0}','{1}','{2}','{3}');",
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

    public IList<ComplexDataViewModel> GetData()
    {
        if (dtmStart.SelectedDate != null && dtmEnd.SelectedDate != null)
        {
            DateTime startDate = (DateTime)dtmStart.SelectedDate;
            DateTime endDate = (DateTime)dtmEnd.SelectedDate;
            List<string> loggerIds = new List<string>();
            foreach (RadListBoxItem item in listBoxSelectedSites.Items)
            {
                loggerIds.Add(_siteBL.GetSite(item.Value).LoggerId);
            }
            var listDailyComplexData = _complexDataHelper.GetDailyComplexData_Multiple(loggerIds, startDate, endDate);

            //var tempMaxFlow = listDailyComplexData.Max(d => d.MaxFlowRate);
            //var maxFlow = listDailyComplexData.Where(d => d.MaxFlowRate == tempMaxFlow).ToList();

            //var tempMinFlow = listDailyComplexData.Min(d => d.MinFlowRate);
            //var minFlow = listDailyComplexData.Where(d => d.MinFlowRate == tempMinFlow).ToList();

            //var tempMaxPress = listDailyComplexData.Max(d => d.MaxPressure);
            //var maxPress = listDailyComplexData.Where(d => d.MaxPressure == tempMaxPress).ToList();

            //var tempMinPress = listDailyComplexData.Min(d => d.MinPressure);
            //var minPress = listDailyComplexData.Where(d => d.MinPressure == tempMinPress).ToList();

            return listDailyComplexData;
        }
        else return null;
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        if (dtmStart.SelectedDate == null)
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa nhập ngày bắt đầu.";
            dtmStart.Focus();
            return;
        }
        if (dtmEnd.SelectedDate == null)
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa nhập ngày kết thúc.";
            dtmEnd.Focus();
            return;
        }
        DateTime startDate = (DateTime)dtmStart.SelectedDate;
        DateTime endDate = (DateTime)dtmEnd.SelectedDate;

        grv.DataSource = GetData();
        grv.DataBind();
        grv.ExportSettings.FileName = "Daily_" + startDate.ToString("yyyy_MM_dd") + "_" + endDate.ToString("yyyy_MM_dd");
    }



    protected void btnExport_Click(object sender, EventArgs e)
    {

        string dateTimeFormat = "dd/MM/yyyy";
        //var site = _siteBL.GetSite(cboSites.SelectedValue);
        

        DateTime? startDate = dtmStart.SelectedDate;
        DateTime? endDate = dtmEnd.SelectedDate;

        string caption = "";

        if (startDate != null && endDate != null)
        {
            string strStartDate = ((DateTime)dtmStart.SelectedDate).ToString(dateTimeFormat);
            string strEndDate = ((DateTime)dtmEnd.SelectedDate).ToString(dateTimeFormat);
            //caption = site.SiteAliasName
            caption = "Daily_"
            + " Từ ngày " + strStartDate
            + " đến ngày " + strEndDate;
        }
        else
        {
            caption = "Daily_";
        }

        this.grv.MasterTableView.Caption = caption;

        this.grv.GridLines = GridLines.Both;
        this.grv.BorderStyle = BorderStyle.Solid;
        this.grv.MasterTableView.GetColumn("lnkColumn").Display = false;
        try
        {
            grv.MasterTableView.ExportToExcel();
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }

    protected void listBoxSelectedSites_Dropped(object sender, RadListBoxDroppedEventArgs e)
    {
        if (e.HtmlElementID == listBoxSites.ClientID)
        {

            if (listBoxSites.SelectedItem != null)
            {

                foreach (RadListBoxItem item in e.SourceDragItems)
                {

                    bool flag = true;

                    RadListBoxItem dItem = new RadListBoxItem(item.Text, item.Value);

                    foreach (RadListBoxItem selectedItem in listBoxSelectedSites.Items)
                    {
                        if (selectedItem.Value == dItem.Value)
                        {
                            flag = false;
                        }
                    }

                    if (flag)
                    {
                        listBoxSelectedSites.Items.Add(dItem);
                    }
                }
            }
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