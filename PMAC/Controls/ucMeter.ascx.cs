using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PMAC.BLL;

public partial class Controls_ucMeter : System.Web.UI.UserControl
{
    MeterBL _meterBL = new MeterBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (string.IsNullOrEmpty(cboSerials.Text))
        {
            ntf.Text = "Chưa nhập số seri đồng hồ.";
            cboSerials.Focus();
            return;
        }
        var meter = GetControlValues();
        var dbMeter = _meterBL.GetMeter(cboSerials.Text);
        if (dbMeter == null)
        {
            _meterBL.InsertMeter(meter);
            SerialDataSource.DataBind();
            cboSerials.DataBind();
            ntf.Text = "Đã thêm mới đồng hồ.";
        }
        else
        {
            _meterBL.UpdateMeter(meter, dbMeter);
            ntf.Text = "Đã cập nhật dữ liệu đồng hồ.";
        }
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (string.IsNullOrEmpty(cboSerials.Text))
        {
            ntf.Text = "Chưa nhập số seri đồng hồ.";
            cboSerials.Focus();
            return;
        }
        var meter = _meterBL.GetMeter(cboSerials.Text);
        if (meter != null)
        {
            try
            {
                _meterBL.DeleteMeter(meter);
                SetControlDefault();
                SerialDataSource.DataBind();
                cboSerials.DataBind();
                ntf.Text = "Đã xóa đồng hồ.";
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }
        else
        {
            ntf.Text = "Không tồn tại số seri đồng hồ đã nhập.";
        }
    }

    private void SetControlDefault()
    {
        cboSerials.SelectedIndex = -1;
        cboSerials.Text = string.Empty;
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
        dtmReceipt.SelectedDate =null;
        cboSize.SelectedIndex = -1;
        cboSize.Text = string.Empty;
        cboStatus.SelectedIndex = -1;
        cboStatus.Text = string.Empty;
    }

    private t_Meters GetControlValues()
    {
        t_Meters meter = new t_Meters();
        meter.AccreditationDocument = txtAccreditation.Text;
        meter.ApprovalDecision = txtApprovalDecision.Text;
        meter.Approved = chkApproved.Checked;
        meter.ApprovedDate = dtmApproved.SelectedDate;
        meter.Description = txtDescription.Text;
        meter.Installed = chkInstalled.Checked;
        meter.Marks = cboMarks.Text;
        meter.Model = cboModels.Text;
        meter.Provider = cboProviders.Text;
        meter.ReceiptDate = dtmReceipt.SelectedDate;
        meter.Serial = cboSerials.Text;
        short size = 0;
        bool parseSuccess;
        parseSuccess = short.TryParse(cboSize.Text, out size);
        meter.Size = size;
        meter.Status = cboStatus.Text;
        return meter;
    }

    private void SetControlValues(t_Meters meter)
    {
        txtAccreditation.Text = meter.AccreditationDocument;
        txtApprovalDecision.Text = meter.ApprovalDecision;
        chkApproved.Checked = meter.Approved ?? false;
        dtmApproved.SelectedDate = meter.ApprovedDate;
        txtDescription.Text = meter.Description;
        chkInstalled.Checked = meter.Installed ?? false;
        cboMarks.Text = meter.Marks;
        cboModels.Text = meter.Model;
        cboProviders.Text = meter.Provider;
        dtmReceipt.SelectedDate = meter.ReceiptDate;
        cboSerials.Text = meter.Serial;
        cboSize.Text = meter.Size.ToString();
        cboStatus.SelectedValue = meter.Status;
    }

    protected void cboSerials_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        var meter = _meterBL.GetMeter(cboSerials.Text);
        if (meter != null)
        {
            SetControlValues(meter);
        }
    }
}