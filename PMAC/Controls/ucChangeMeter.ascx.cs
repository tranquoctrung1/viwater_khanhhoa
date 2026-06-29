using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PMAC.BLL;

public partial class Controls_ucChangeMeter : System.Web.UI.UserControl
{
    MeterHistoryBL _meterHistoryBL = new MeterHistoryBL();
    MeterBL _meterBL = new MeterBL();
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
            ntf.Text = "Chưa nhập ngày thay đồng hồ.";
            dtmChange.Focus();
            return;
        }
        var history = GetControlValues();
        var dbHistory = _meterHistoryBL.GetMeterHistory(history.SiteID, history.DateChanged);
        if (dbHistory == null)
        {
            try
            {
                _meterHistoryBL.InsertMeterHistory(history);
                ntf.Text = "Đã thêm lịch sử đồng hồ.";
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
                _meterHistoryBL.UpdateMeterHistory(history, dbHistory);
                ntf.Text = "Đã cập nhật lịch sử đồng hồ.";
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
            ntf.Text = "Chưa nhập ngày thay đồng hồ.";
            dtmChange.Focus();
            return;
        }
        var history = GetControlValues();
        var dbHistory = _meterHistoryBL.GetMeterHistory(history.SiteID, history.DateChanged);
        if (dbHistory == null)
        {
            ntf.Text = "Không tồn tại lịch sử.";
            return;
        }
        else
        {
            try
            {
                _meterHistoryBL.DeleteMeterHistory(history);
                ntf.Text = "Đã xóa lịch sử đồng hồ.";
                SetDefaultValues();
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
            }
        }
    }

    private t_Meter_Histories GetControlValues()
    {
        t_Meter_Histories meterHistory = new t_Meter_Histories();
        meterHistory.DateChanged = (DateTime)dtmChange.SelectedDate;
        meterHistory.Description = txtDescription.Text;
        meterHistory.NewMeterSerial = cboNewSerials.SelectedValue;
        meterHistory.OldMeterSerial = cboOldSerials.SelectedValue;
        meterHistory.NewIndex = nmrNewIndex.Value;
        meterHistory.OldIndex = nmrOldIndex.Value;
        meterHistory.SiteID = cboSiteID.SelectedValue;
        var oldMeter=_meterBL.GetMeter(meterHistory.OldMeterSerial);
        var newMeter=_meterBL.GetMeter(meterHistory.NewMeterSerial);
        meterHistory.OldAccreditation = (oldMeter == null ? null : oldMeter.AccreditationDocument);
        meterHistory.NewAccreditation = (newMeter == null ? null : newMeter.AccreditationDocument);
        return meterHistory;
    }

    private void SetControlValues(t_Meter_Histories meterHistory)
    {
        var site = _siteBL.GetSite(meterHistory.SiteID);
        cboSiteID.Text = site.SiteAliasName;

        dtmChange.SelectedDate = meterHistory.DateChanged;
        cboOldSerials.SelectedValue = meterHistory.OldMeterSerial;
        cboNewSerials.SelectedValue = meterHistory.NewMeterSerial;
        nmrOldIndex.Value = meterHistory.OldIndex;
        nmrNewIndex.Value = meterHistory.NewIndex;
        txtDescription.Text = meterHistory.Description;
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
        nmrNewIndex.Value = null;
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
            ntf.Text = "Chưa nhập ngày thay đồng hồ.";
            dtmChange.Focus();
            return;
        }
        var history = _meterHistoryBL.GetMeterHistory(cboSiteID.SelectedValue, (DateTime)dtmChange.SelectedDate);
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