using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PMAC.BLL;

public partial class Controls_ucLogger : System.Web.UI.UserControl
{
    LoggerBL _loggerBL = new LoggerBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        if (string.IsNullOrEmpty(cboSerials.Text))
        {
            ntf.Text = "Chưa nhập số seri logger.";
            cboSerials.Focus();
            return;
        }
        var logger = GetControlValues();
        var dbLogger = _loggerBL.GetLogger(cboSerials.Text);
        if (dbLogger == null)
        {
            try
            {
                _loggerBL.InsertLogger(logger);
                ntf.Text = "Đã thêm mới logger.";
                Serial_DataSource.DataBind();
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
                _loggerBL.UpdateLogger(logger, dbLogger);
                ntf.Text = "Đã cập nhật logger.";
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
            ntf.Text = "Chưa nhập số seri logger.";
            cboSerials.Focus();
            return;
        }
        var logger = _loggerBL.GetLogger(cboSerials.Text);
        if (logger != null)
        {
            try
            {
                _loggerBL.DeleteLogger(logger);
                ntf.Text = "Đã xóa logger.";
                SetControlDefault();
                Serial_DataSource.DataBind();
                cboSerials.DataBind();
            }
            catch (Exception ex)
            {
                ntf.Text = "Lỗi: " + ex.Message;
                throw;
            }
        }
        else
        {
            ntf.Text = "Không tồn tại seri logger.";
        }
        cboSerials.Focus();
    }

    private void SetControlDefault()
    {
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
        cboStatus.SelectedIndex = -1;
        cboStatus.Text = string.Empty;
    }

    private t_Loggers GetControlValues()
    {
        t_Loggers logger = new t_Loggers();
        logger.Description = txtDescription.Text;
        logger.Installed = chkInstalled.Checked;
        logger.Marks = cboMarks.Text;
        logger.Model = cboModels.Text;
        logger.Provider = cboProviders.Text;
        logger.ReceiptDate = dtmReceipt.SelectedDate;
        logger.Serial = cboSerials.Text;
        logger.Status = cboStatus.Text;
        return logger;
    }

    private void SetControlValues(t_Loggers logger)
    {
        txtDescription.Text = logger.Description;
        chkInstalled.Checked = logger.Installed ?? false;
        cboMarks.Text = logger.Marks;
        cboModels.Text = logger.Model;
        cboProviders.Text = logger.Provider;
        dtmReceipt.SelectedDate = logger.ReceiptDate;
        cboSerials.Text = logger.Serial;
        cboStatus.Text = logger.Status;
    }

    protected void cboSerials_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        var logger = _loggerBL.GetLogger(cboSerials.Text);
        if (logger != null)
        {
            SetControlValues(logger);
        }
    }
}