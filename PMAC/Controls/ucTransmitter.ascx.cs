using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PMAC.BLL;

public partial class Controls_ucTransmitter : System.Web.UI.UserControl
{
    TransmitterBL _transmitterBL = new TransmitterBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (string.IsNullOrEmpty(cboSerials.Text))
        {
            ntf.Text = "Chưa nhập số seri bộ hiển thị.";
            cboSerials.Focus();
            return;
        }
        var transmitter = GetControlValues();
        var dbTransmitter=_transmitterBL.GetTransmitter(cboSerials.Text);
        if (dbTransmitter == null)
        {
            try
            {
                _transmitterBL.InsertTransmitter(transmitter);
                ntf.Text = "Đã thêm mới bộ hiển thị.";
                SerialDataSource.DataBind();
                cboSerials.DataBind();
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }
        else
        {
            try
            {
                _transmitterBL.UpdateTransmitter(transmitter, dbTransmitter);
                ntf.Text = "Đã cập nhật bộ hiển thị.";
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (string.IsNullOrEmpty(cboSerials.Text))
        {
            ntf.Text = "Chưa nhập số seri bộ hiển thị.";
            cboSerials.Focus();
            return;
        }
        var transmitter = _transmitterBL.GetTransmitter(cboSerials.Text);
        if (transmitter != null)
        {
            try
            {
                _transmitterBL.DeleteTransmitter(transmitter);
                ntf.Text = "Đã xóa bộ hiển thị.";
                SerialDataSource.DataBind();
                cboSerials.DataBind();
                SetControlDefault();
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }
        else
        {
            ntf.Text = "Không tồn tại bộ hiển thị.";
            SetControlDefault();
        }
        cboSerials.Focus();
    }

    private void SetControlDefault()
    {
        txtAccreditation.Text = string.Empty;
        txtApprovalDecision.Text = string.Empty; ;
        chkApproved.Checked = false;
        dtmApproved.SelectedDate = null;
        txtDescription.Text = string.Empty;
        chkInstalled.Checked = false;
        cboMarks.SelectedIndex = -1;
        cboMarks.Text = string.Empty;
        cboModels.SelectedIndex = -1;
        cboModels.Text = string.Empty;
        cboProviders.SelectedIndex = -1;
        cboProviders.Text = string.Empty;
        dtmReceipt.SelectedDate = null;
        cboSerials.SelectedIndex = -1;
        cboSerials.Text = string.Empty;
        cboSize.SelectedIndex = -1;
        cboSize.Text = string.Empty;
        cboStatus.SelectedIndex = -1;
        cboStatus.Text = string.Empty;
    }

    private t_Transmitters GetControlValues()
    {
        t_Transmitters transmitter = new t_Transmitters();
        transmitter.AccreditationDocument = txtAccreditation.Text;
        transmitter.ApprovalDecision = txtApprovalDecision.Text;
        transmitter.Approved = chkApproved.Checked;
        transmitter.ApprovedDate = dtmApproved.SelectedDate;
        transmitter.Description = txtDescription.Text;
        transmitter.Installed = chkInstalled.Checked;
        transmitter.Marks = cboMarks.Text;
        transmitter.Model = cboModels.Text;
        transmitter.Provider = cboProviders.Text;
        transmitter.ReceiptDate = dtmReceipt.SelectedDate;
        transmitter.Serial = cboSerials.Text;
        short size = 0;
        bool parseSuccess;
        parseSuccess = short.TryParse(cboSize.Text, out size);
        transmitter.Size = size;
        transmitter.Status = cboStatus.Text;
        return transmitter;
    }

    private void SetControlValues(t_Transmitters transmitter)
    {
        txtAccreditation.Text = transmitter.AccreditationDocument;
        txtApprovalDecision.Text = transmitter.ApprovalDecision;
        chkApproved.Checked = transmitter.Approved ?? false;
        dtmApproved.SelectedDate = transmitter.ApprovedDate;
        txtDescription.Text = transmitter.Description;
        chkInstalled.Checked = transmitter.Installed ?? false;
        cboMarks.Text = transmitter.Marks;
        cboModels.Text = transmitter.Model;
        cboProviders.Text = transmitter.Provider;
        dtmReceipt.SelectedDate = transmitter.ReceiptDate;
        cboSerials.Text = transmitter.Serial;
        cboSize.Text = transmitter.Size.ToString();
        cboStatus.Text = transmitter.Status;
    }

    protected void cboSerials_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        var transmitter = _transmitterBL.GetTransmitter(cboSerials.Text);
        if (transmitter != null)
        {
            SetControlValues(transmitter);
        }
    }
}