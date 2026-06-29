using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PMAC.BLL;

public partial class Controls_ucChangeLogger : System.Web.UI.UserControl
{
    LoggerHistoryBL _loggerHistoryBL = new LoggerHistoryBL();
    LoggerBL _loggerBL = new LoggerBL();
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
            ntf.Text = "Chưa nhập ngày thay logger.";
            dtmChange.Focus();
            return;
        }
        var history = GetControlValues();
        var dbHistory = _loggerHistoryBL.GetLoggerHistory(history.SiteID, history.DateChanged);
        if (dbHistory == null)
        {
            try
            {
                _loggerHistoryBL.InsertLoggerHistory(history);
                ntf.Text = "Đã thêm lịch sử logger.";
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
                _loggerHistoryBL.UpdateLoggerHistory(history, dbHistory);
                ntf.Text = "Đã cập nhật lịch sử logger.";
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
            ntf.Text = "Chưa nhập ngày thay logger.";
            dtmChange.Focus();
            return;
        }
        var history = GetControlValues();
        var dbHistory = _loggerHistoryBL.GetLoggerHistory(history.SiteID, history.DateChanged);
        if (dbHistory == null)
        {
            ntf.Text = "Không tồn tại lịch sử.";
            return;
        }
        else
        {
            try
            {
                _loggerHistoryBL.DeleteLoggerHistory(history);
                ntf.Text = "Đã xóa lịch sử logger.";
                SetDefaultValues();
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
            }
        }
    }

    private t_Logger_Histories GetControlValues()
    {
        t_Logger_Histories loggerHistory = new t_Logger_Histories();
        loggerHistory.DateChanged = (DateTime)dtmChange.SelectedDate;
        loggerHistory.Description = txtDescription.Text;
        loggerHistory.NewLoggerSerial = cboNewSerials.SelectedValue;
        loggerHistory.OldLoggerSerial = cboOldSerials.SelectedValue;
        loggerHistory.Index = nmrOldIndex.Value;
        loggerHistory.SiteID = cboSiteID.SelectedValue;
        var oldLogger = _loggerBL.GetLogger(loggerHistory.OldLoggerSerial);
        var newLogger = _loggerBL.GetLogger(loggerHistory.NewLoggerSerial);
        return loggerHistory;
    }

    private void SetControlValues(t_Logger_Histories loggerHistory)
    {
        var site = _siteBL.GetSite(loggerHistory.SiteID);
        cboSiteID.Text = site.SiteAliasName;

        dtmChange.SelectedDate = loggerHistory.DateChanged;
        cboOldSerials.SelectedValue = loggerHistory.OldLoggerSerial;
        cboNewSerials.SelectedValue = loggerHistory.NewLoggerSerial;
        nmrOldIndex.Value = loggerHistory.Index;
        txtDescription.Text = loggerHistory.Description;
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
            ntf.Text = "Chưa nhập Mã vị trí (Alias name).";
            cboSiteID.Focus();
            return;
        }
        if (dtmChange.SelectedDate == null)
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa nhập ngày thay logger.";
            dtmChange.Focus();
            return;
        }
        var history = _loggerHistoryBL.GetLoggerHistory(cboSiteID.SelectedValue, (DateTime)dtmChange.SelectedDate);
        if (history == null)
        {
            ntf.VisibleOnPageLoad = true;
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