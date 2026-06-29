using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;


public partial class Controls_ucStaff : System.Web.UI.UserControl
{
    StaffBL _staffBL = new StaffBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboStaffs.Focus();
        }
        msg.Text = string.Empty;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        string staffID = cboStaffs.Text;
        var staff = GetStaff();
        var dbStaff = _staffBL.GetStaff(staffID);
        if (dbStaff == null)
        {
            _staffBL.InsertStaff(staff);
            msg.Text = "Đã thêm mới nhân viên.";
            ReBind();
        }
        else
        {
            _staffBL.UpdateStaff(staff, dbStaff);
            msg.Text = "Đã cập nhật thông tin nhân viên.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        string staffID = cboStaffs.Text;
        var staff = _staffBL.GetStaff(staffID);
        if (staff != null)
        {
            _staffBL.DeleteStaff(staff);
            msg.Text = "Đã xóa nhân viên.";
            ReBind();
            SetEmpty();
        }
    }

    protected void cboStaffs_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        string staffID = cboStaffs.Text;
        var staff = _staffBL.GetStaff(staffID);
        if (staff != null)
        {
            SetValues(staff);
        }
        txtFirstName.Focus();
    }

    private void ReBind()
    {
        StaffsDataSource.DataBind();
        cboStaffs.DataBind();
    }

    private void SetValues(t_Staffs staff)
    {
        cboStaffs.Text = staff.StaffId;
        txtAddress.Text = staff.Address;
        txtFirstName.Text = staff.FirstName;
        txtLastName.Text = staff.LastName;
        txtTel.Text = staff.TelephoneNumber;
    }

    private void SetEmpty()
    {
        cboStaffs.Text = string.Empty;
        txtAddress.Text = string.Empty;
        txtFirstName.Text = string.Empty;
        txtLastName.Text = string.Empty;
        txtTel.Text = string.Empty;
    }

    private t_Staffs GetStaff()
    {
        t_Staffs staff = new t_Staffs();
        staff.Address = txtAddress.Text;
        staff.FirstName = txtFirstName.Text;
        staff.LastName = txtLastName.Text;
        staff.StaffId = cboStaffs.Text;
        staff.TelephoneNumber = txtTel.Text;
        return staff;
    }
}