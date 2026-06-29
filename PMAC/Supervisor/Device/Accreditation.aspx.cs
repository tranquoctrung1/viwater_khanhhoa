using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;


public partial class Supervisor_Device_Accreditation : System.Web.UI.Page
{
    AccreditationBL _accreditationBL = new AccreditationBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        lblMessage.Visible = false;
        if (!IsPostBack)
        {
            string accreditation = Request.QueryString["acc"];
            cboAccreditationDocuments.Text = accreditation;
            BindData();
        }
    }

    private void BindData()
    {
        var accreditation = _accreditationBL.GetAccreditation(cboAccreditationDocuments.Text);
        if (accreditation != null)
        {
            SetControlValues(accreditation);
        }
    }

    protected void cboAccreditationDocuments_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        BindData();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        lblMessage.Visible = true;
        if (string.IsNullOrEmpty(cboAccreditationDocuments.Text))
        {
            lblMessage.Text = "Chưa nhập giấy kiểm định hoặc ngày kiểm định.";
            cboAccreditationDocuments.Focus();
            return;
        }
        if (dtmAccredited.SelectedDate == null)
        {
            lblMessage.Text = "Chưa nhập ngày kiểm định.";
            dtmAccredited.Focus();
            return;
        }
        if (string.IsNullOrEmpty(cboMeter.Text))
        {
            lblMessage.Text = "Chưa nhập seri đồng hồ.";
            cboMeter.Focus();
            return;
        }
        var accreditation = GetControlValues();
        var dbAccreditation = _accreditationBL.GetAccreditation(cboAccreditationDocuments.Text);
        if (dbAccreditation == null)
        {
            try
            {
                _accreditationBL.InsertAccreditation(accreditation);
                lblMessage.Text = "Đã thêm mới giấy kiểm định.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }
        else
        {
            try
            {
                _accreditationBL.UpdateAccreditation(accreditation, dbAccreditation);
                lblMessage.Text = "Đã sửa thông tin kiểm định.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        lblMessage.Visible = true;
        if (string.IsNullOrEmpty(cboAccreditationDocuments.Text))
        {
            lblMessage.Text = "Chưa nhập giấy kiểm định.";
            cboAccreditationDocuments.Focus();
            return;
        }
        var accreditation = GetControlValues();
        var dbAccreditation = _accreditationBL.GetAccreditation(cboAccreditationDocuments.Text);
        if (dbAccreditation != null)
        {
            try
            {
                _accreditationBL.DeleteAccreditation(accreditation);
                SetControlDefault();
                BindData();
                lblMessage.Text = "Đã xóa thông tin kiểm định.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }
    }

    private void SetControlDefault()
    {
        cboAccreditationDocuments.SelectedIndex = -1;
        cboAccreditationDocuments.Text = string.Empty;
        cboMeter.SelectedValue = string.Empty;
        cboTransmitter.SelectedValue = string.Empty;
        cboAccreditationTypes.SelectedIndex = -1;
        dtmAccredited.SelectedDate = null;
        dtmExpiry.SelectedDate = null;
    }

    private void SetControlValues(t_Accreditations accreditation)
    {
        cboAccreditationDocuments.Text = accreditation.AccreditationDocument;
        cboAccreditationTypes.SelectedValue = accreditation.AccreditationType;
        cboMeter.SelectedValue = accreditation.MeterSerial;
        cboTransmitter.SelectedValue = accreditation.TransmitterSerial;
        dtmAccredited.SelectedDate = accreditation.AccreditationDate;
        dtmExpiry.SelectedDate = accreditation.ExpiryDate;
    }

    private t_Accreditations GetControlValues()
    {
        t_Accreditations accreditation = new t_Accreditations();
        accreditation.AccreditationDate = (DateTime)dtmAccredited.SelectedDate;
        accreditation.AccreditationDocument = cboAccreditationDocuments.Text;
        accreditation.AccreditationType = cboAccreditationTypes.SelectedValue;
        accreditation.Description = txtDescription.Text;
        accreditation.ExpiryDate = dtmExpiry.SelectedDate;
        accreditation.MeterSerial = string.IsNullOrEmpty(cboMeter.Text) ? null : cboMeter.Text;
        accreditation.TransmitterSerial = string.IsNullOrEmpty(cboTransmitter.Text) ? null : cboTransmitter.Text;
        return accreditation;
    }
}