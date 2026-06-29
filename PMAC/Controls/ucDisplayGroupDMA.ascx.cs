using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;


public partial class Controls_ucDisplayGroupDMA : System.Web.UI.UserControl
{
    
    DisplayGroupDmaBL _DisplayGroupDmaBL = new DisplayGroupDmaBL();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboDisplayGroupsDma.Focus();
        }
        msg.Text = string.Empty;
    }
    protected void cboDisplayGroupsDma_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        string groupID = cboDisplayGroupsDma.Text;
        var group = _DisplayGroupDmaBL.GetDisplayGroup(groupID);
        if (group != null)
        {
            SetValues(group);
        }
        txtDescription.Focus();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(cboDisplayGroupsDma.Text))
        {
            msg.Text = "Chưa nhập Dma.";
            return;
        }

        var group = GetDisplayGroup();
        var dbGroup = _DisplayGroupDmaBL.GetDisplayGroup(cboDisplayGroupsDma.Text);
        if (dbGroup == null)
        {
            _DisplayGroupDmaBL.InsertDisplayGroup(group);
            msg.Text = "Đã thêm mới Dma.";
            ReBind();
        }
        else
        {
            _DisplayGroupDmaBL.UpdateDisplayGroup(group, dbGroup);
            msg.Text = "Đã cập nhật Dma.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(cboDisplayGroupsDma.Text))
        {
            msg.Text = "Chưa nhập nhóm hiển thị.";
            return;
        }

        var group = GetDisplayGroup();
        if (group != null)
        {
            _DisplayGroupDmaBL.DeleteDisplayGroup(group);
            msg.Text = "Đã xóa nhóm hiển thị.";
            ReBind();
            SetEmpty();
        }
    }

    private void ReBind()
    {
        DisplayGroupsDataSource.DataBind();
        cboDisplayGroupsDma.DataBind();
    }

    private t_DisplayDma GetDisplayGroup()
    {
        t_DisplayDma group = new t_DisplayDma();
        group.CodeDma = cboDisplayGroupsDma.Text;
        group.NameDma = txtDescription.Text;
        return group;
    }

    private void SetValues(t_DisplayDma group)
    {
        cboDisplayGroupsDma.Text = group.CodeDma;
        txtDescription.Text = group.NameDma;
    }

    private void SetEmpty()
    {
        cboDisplayGroupsDma.Text = string.Empty;
        txtDescription.Text = string.Empty;
    }
}