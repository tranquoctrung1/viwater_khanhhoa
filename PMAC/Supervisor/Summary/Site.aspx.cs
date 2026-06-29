using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using PMAC.BLL;

public partial class Supervisor_Summary_Site : System.Web.UI.Page
{
    SiteBL _siteBL = new SiteBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
        }
    }

    private void BindData()
    {
        grv.DataSource = _siteBL.GetSiteByConds(GetConsumers(),
            GetStatus(),
            GetAvailabilities(),
            GetLoggerModels()
            );
        grv.DataBind();
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        BindData();
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            grv.ExportSettings.FileName = "Điểm lắp đặt";
            grv.MasterTableView.ExportToExcel();
        }
        catch (Exception ex)
        {

            //throw;
        }
    }
    protected void grv_ItemDataBound(object sender, Telerik.Web.UI.GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            dataItem["STT"].Text = (e.Item.ItemIndex + 1).ToString();
        }
    }

    private List<string> GetConsumers()
    {
        List<string> list = new List<string>();
        foreach (ListItem item in chkListConsumers.Items)
        {
            if (item.Selected)
            {
                list.Add(item.Value);
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListConsumers.Items)
            {
                list.Add(item.Value);
            }
            list.Add("");
        }
        return list;
    }

    private List<string> GetStatus()
    {
        List<string> list = new List<string>();
        foreach (ListItem item in chkListStatus.Items)
        {
            if (item.Selected)
            {
                list.Add(item.Value);
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListStatus.Items)
            {
                list.Add(item.Value);
            }
            list.Add("");
        }
        return list;
    }

    private List<string> GetAvailabilities()
    {
        List<string> list = new List<string>();
        foreach (ListItem item in chkListAvailabilities.Items)
        {
            if (item.Selected)
            {
                list.Add(item.Value);
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListAvailabilities.Items)
            {
                list.Add(item.Value);
            }
            list.Add("");
        }
        return list;
    }

    private List<string> GetLoggerModels()
    {
        List<string> list = new List<string>();
        foreach (ListItem item in chkListLoggerModels.Items)
        {
            if (item.Selected)
            {
                list.Add(item.Value);
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListLoggerModels.Items)
            {
                list.Add(item.Value);
            }
            list.Add("");
        }
        return list;
    }
}