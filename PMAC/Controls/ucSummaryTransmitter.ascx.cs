using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using PMAC.BLL;

public partial class Controls_ucSummaryTransmitter : System.Web.UI.UserControl
{
    TransmitterBL _transmitterBL = new TransmitterBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
        }
    }

    private List<string> GetProviders()
    {
        List<string> list = new List<string>();
        foreach (ListItem item in chkListProviders.Items)
        {
            if (item.Selected)
            {
                list.Add(item.Value);
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListProviders.Items)
            {
                list.Add(item.Value);
            }
            list.Add("");
        }
        return list;
    }

    private List<string> GetMarks()
    {
        List<string> list = new List<string>();
        foreach (ListItem item in chkListMarks.Items)
        {
            if (item.Selected)
            {
                list.Add(item.Value);
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListMarks.Items)
            {
                list.Add(item.Value);
            }
            list.Add("");
        }
        return list;
    }

    private List<short> GetSizes()
    {
        List<short> list = new List<short>();
        foreach (ListItem item in chkListSizes.Items)
        {
            if (item.Selected)
            {
                list.Add(short.Parse(item.Value));
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListSizes.Items)
            {
                list.Add(short.Parse(item.Value));
            }
            list.Add(0);
        }
        return list;
    }

    private List<string> GetModels()
    {
        List<string> list = new List<string>();
        foreach (ListItem item in chkListModels.Items)
        {
            if (item.Selected)
            {
                list.Add(item.Value);
            }
        }
        if (list.Count == 0)
        {
            foreach (ListItem item in chkListModels.Items)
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

    private List<bool> GetInstalleds()
    {
        List<bool> list = new List<bool>();
        foreach (ListItem item in chkListInstalled.Items)
        {
            if (item.Selected)
            {
                list.Add(bool.Parse(item.Value));
            }
        }
        if (list.Count == 0)
        {
            list.Add(true);
            list.Add(false);
        }
        return list;
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        BindData();
    }

    private void BindData()
    {
        grv.DataSource=_transmitterBL.GetTransmitterByConds(GetProviders(),
            GetMarks(),
            GetSizes(),
            GetModels(),
            GetStatus(),
            GetInstalleds()
            );
        grv.DataBind();
    }

    protected void btnExport_Click(object sender, EventArgs e)
    {
        try
        {
            grv.ExportSettings.FileName = "Bộ hiển thị";
            grv.MasterTableView.ExportToExcel();
        }
        catch (Exception ex)
        {

            //throw;
        }
    }

    protected void grv_ItemDataBound(object sender, GridItemEventArgs e)
    {
        if (e.Item is GridDataItem)
        {
            GridDataItem dataItem = (GridDataItem)e.Item;
            dataItem["STT"].Text = (e.Item.ItemIndex + 1).ToString();
        }
    }
}