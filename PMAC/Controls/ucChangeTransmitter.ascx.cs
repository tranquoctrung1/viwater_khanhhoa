using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;


public partial class Controls_ucChangeTransmitter : System.Web.UI.UserControl
{
    TransmitterHistoryBL _transmitterHistoryBL = new TransmitterHistoryBL();
    TransmitterBL _transmitterBL = new TransmitterBL();
    SiteBL _siteBL = new SiteBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (string.IsNullOrEmpty(cboSiteID.SelectedValue))
        {
            ntf.Text = "Chưa nhập Mã vị trí (Alias name).";
            cboSiteID.Focus();
            return;
        }
        if (dtmChange.SelectedDate == null)
        {
            ntf.Text = "Chưa nhập ngày thay bộ hiển thị.";
            dtmChange.Focus();
            return;
        }
        var history = GetControlValues();
        var dbHistory = _transmitterHistoryBL.GetTransmitterHistory(history.SiteID, history.DateChanged);
        if (dbHistory == null)
        {
            try
            {
                _transmitterHistoryBL.InsertTransmitterHistory(history);
                ntf.Text = "Đã thêm lịch sử bộ hiển thị.";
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
                _transmitterHistoryBL.UpdateTransmitterHistory(history, dbHistory);
                ntf.Text = "Đã cập nhật lịch sử bộ hiển thị.";
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
                //throw;
            }
        }

    }

    protected void btnOK_Clicked(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (string.IsNullOrEmpty(cboSiteID.SelectedValue))
        {
            ntf.Text = "Chưa nhập Mã vị trí (Alias name).";
            cboSiteID.Focus();
            return;
        }
        if (dtmChange.SelectedDate == null)
        {
            ntf.Text = "Chưa nhập ngày thay bộ hiển thị.";
            dtmChange.Focus();
            return;
        }
        var history = GetControlValues();
        var dbHistory = _transmitterHistoryBL.GetTransmitterHistory(history.SiteID, history.DateChanged);
        if (dbHistory == null)
        {
            ntf.Text = "Không tồn tại lịch sử.";
            return;
        }
        else
        {
            try
            {
                _transmitterHistoryBL.DeleteTransmitterHistory(history);
                ntf.Text = "Đã xóa lịch sử bộ hiển thị.";
                SetDefaultValues();
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
            }
        }
    }

    private t_Transmitter_Histories GetControlValues()
    {
        t_Transmitter_Histories transmitterHistory = new t_Transmitter_Histories();
        transmitterHistory.DateChanged = (DateTime)dtmChange.SelectedDate;
        transmitterHistory.Description = txtDescription.Text;
        transmitterHistory.NewTransmitterSerial = cboNewSerials.SelectedValue;
        transmitterHistory.OldTransmitterSerial = cboOldSerials.SelectedValue;
        transmitterHistory.Index = nmrOldIndex.Value;
        transmitterHistory.SiteID = cboSiteID.SelectedValue;
        var oldTransmitter = _transmitterBL.GetTransmitter(transmitterHistory.OldTransmitterSerial);
        var newTransmitter = _transmitterBL.GetTransmitter(transmitterHistory.NewTransmitterSerial);
        transmitterHistory.OldAccreditation = (oldTransmitter == null ? null : oldTransmitter.AccreditationDocument);
        transmitterHistory.NewAccreditation = (newTransmitter == null ? null : newTransmitter.AccreditationDocument);
        return transmitterHistory;
    }

    private void SetControlValues(t_Transmitter_Histories transmitterHistory)
    {
        var site =  _siteBL.GetSite(transmitterHistory.SiteID);
        cboSiteID.Text = site.SiteAliasName ;

        dtmChange.SelectedDate = transmitterHistory.DateChanged;
        cboOldSerials.SelectedValue = transmitterHistory.OldTransmitterSerial;
        cboNewSerials.SelectedValue = transmitterHistory.NewTransmitterSerial;
        nmrOldIndex.Value = transmitterHistory.Index;
        txtDescription.Text = transmitterHistory.Description;
    }

    private void SetDefaultValues()
    {
        cboSiteID.SelectedIndex = 0;
        cboSiteID.Text = string.Empty;
        dtmChange.SelectedDate = null;
        cboOldSerials.SelectedIndex = -1;
        cboOldSerials.Text = string.Empty;
        cboNewSerials.SelectedIndex = -1;
        cboNewSerials.Text = string.Empty;
        nmrOldIndex.Value = null;
        txtDescription.Text = string.Empty;
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(cboSiteID.SelectedValue))
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa nhập Mã vị trí (tag name).";
            cboSiteID.Focus();
            return;
        }
        if (dtmChange.SelectedDate == null)
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa nhập ngày thay bộ hiển thị.";
            dtmChange.Focus();
            return;
        }
        var history = _transmitterHistoryBL.GetTransmitterHistory(cboSiteID.SelectedValue, (DateTime)dtmChange.SelectedDate);
        if (history == null)
        {
            ntf.Text = "Không tồn tại lịch sử.";
        }
        else
        {
            SetControlValues(history);
        }
    }
    protected void cboSiteID_DataBound(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboSiteID.SelectedIndex = 0;
        }
    }
}