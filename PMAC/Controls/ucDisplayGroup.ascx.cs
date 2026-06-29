using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;


public partial class Controls_ucDisplayGroup : System.Web.UI.UserControl
{
    DisplayGroupBL _DisplayGroupBL = new DisplayGroupBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboDisplayGroups.Focus();
        }
        msg.Text = string.Empty;
    }

    protected void cboDisplayGroups_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        string groupID = cboDisplayGroups.Text;
        var group = _DisplayGroupBL.GetDisplayGroup(groupID);
        if (group != null)
        {
            SetValues(group);
        }
        txtDescription.Focus();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(cboDisplayGroups.Text))
        {
            msg.Text = "Chưa nhập nhóm hiển thị.";
            return;
        }

        var group = GetDisplayGroup();
        var dbGroup = _DisplayGroupBL.GetDisplayGroup(cboDisplayGroups.Text);
        if (dbGroup == null)
        {
            _DisplayGroupBL.InsertDisplayGroup(group);
            msg.Text = "Đã thêm mới nhóm hiển thị.";
            ReBind();
        }
        else
        {
            _DisplayGroupBL.UpdateDisplayGroup(group, dbGroup);
            msg.Text = "Đã cập nhật nhóm hiển thị.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(cboDisplayGroups.Text))
        {
            msg.Text = "Chưa nhập nhóm hiển thị.";
            return;
        }

        var group = GetDisplayGroup();
        if (group != null)
        {
            _DisplayGroupBL.DeleteDisplayGroup(group);
            msg.Text = "Đã xóa nhóm hiển thị.";
            ReBind();
            SetEmpty();
        }
    }

    private void ReBind()
    {
        DisplayGroupsDataSource.DataBind();
        cboDisplayGroups.DataBind();
    }

    private t_DisplayGroups GetDisplayGroup()
    {
        t_DisplayGroups group = new t_DisplayGroups();
        group.Group = cboDisplayGroups.Text;
        group.Description = txtDescription.Text;
        return group;
    }

    private void SetValues(t_DisplayGroups group)
    {
        cboDisplayGroups.Text = group.Group;
        txtDescription.Text = group.Description;
    }

    private void SetEmpty()
    {
        cboDisplayGroups.Text = string.Empty;
        txtDescription.Text = string.Empty;
    }
}