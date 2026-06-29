using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Telerik.Web.UI;
using PMAC.BLL;


public partial class Supervisor_Site_Config : System.Web.UI.Page
{
    SiteBL _siteBL = new SiteBL();
    MeterHistoryBL _meterHistoryBL = new MeterHistoryBL();
    TransmitterHistoryBL _transmitterHistoryBL = new TransmitterHistoryBL();
    LoggerHistoryBL _loggerHistoryBL = new LoggerHistoryBL();

    LoggerConfigurationBL _loggerConfigurationBL = new LoggerConfigurationBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            for (int i = 1; i <= 31; i++)
            {
                cboStartDays.Items.Add(new Telerik.Web.UI.RadComboBoxItem(i.ToString()));
            }
            for (int i = 0; i < 24; i++)
			{
                cboStartHours.Items.Add(new Telerik.Web.UI.RadComboBoxItem(i.ToString()));
			}
            for (int i = 1; i < 20; i++)
			{
                cboZoomLevels.Items.Add(new Telerik.Web.UI.RadComboBoxItem(i.ToString()));
			}
            for (int i = 0; i < 60; i++)
            {
                cboTimeDelayAlarm.Items.Add(new RadComboBoxItem(i.ToString()));
            }
            cboTimeDelayAlarm.SelectedValue = "30";
            cboZoomLevels.SelectedIndex = 15;
        }
        RadAjaxManager manage = RadAjaxManager.GetCurrent(Page);
        manage.AjaxRequest += new RadAjaxControl.AjaxRequestDelegate(manage_AjaxRequest);
        manage.AjaxSettings.AddAjaxSetting(manage, cboConsumers);
        manage.AjaxSettings.AddAjaxSetting(manage, ConsumersDataSource);
        manage.AjaxSettings.AddAjaxSetting(manage, cboDisplayGroups);
        manage.AjaxSettings.AddAjaxSetting(manage, DisplayGroupsDataSource);
        manage.AjaxSettings.AddAjaxSetting(manage, RadComboBox1);
        manage.AjaxSettings.AddAjaxSetting(manage, ObjectDataSource1);
        ntf.VisibleOnPageLoad = false;
    }

    void manage_AjaxRequest(object sender, AjaxRequestEventArgs e)
    {
        switch (e.Argument)
        {
            case "winAddConsumer_Close":
                ConsumersDataSource.DataBind();
                cboConsumers.DataBind();
                break;
            case "winAddDisplayGroup_Close":
                DisplayGroupsDataSource.DataBind();
                cboDisplayGroups.DataBind();
                break;
            case "winAddDisplayGroupDma_Close":
                ObjectDataSource1.DataBind();
                RadComboBox1.DataBind();
                break;
            default:
                break;
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        bool invalid = IsInvalidInput();
        if (invalid)
        {
            return;
        }
        var dbSite = _siteBL.GetSite(cboSites.Text);
        var site = GetSite();
        var loggerConfiguration = GetLoggerConfiguration();
        var dbLoggerConfiguration = _loggerConfigurationBL.GetLoggerConfiguration(txtLoggerID.Text);        
        if (dbSite ==  null)
        {
            if (dbLoggerConfiguration == null)
            {
                _loggerConfigurationBL.InsertLoggerConfiguration(loggerConfiguration);
                //site.t_Logger_Configurations = loggerConfiguration;
            }
            else
            {
                loggerConfiguration.ForwardFlow = dbLoggerConfiguration.ForwardFlow;
                loggerConfiguration.ReverseFlow = dbLoggerConfiguration.ReverseFlow;
                loggerConfiguration.Pressure1 = dbLoggerConfiguration.Pressure1;
                loggerConfiguration.Pressure2 = dbLoggerConfiguration.Pressure2;

                _loggerConfigurationBL.UpdateLoggerConfiguration(loggerConfiguration, dbLoggerConfiguration);
            }
            _siteBL.InsertSite(site);
            ReBind();
            ntf.Text = "Đã thêm mới điểm lắp đặt.";
        }
        else
        {
            if (dbLoggerConfiguration == null)
            {
                //dbLoggerConfiguration.LoggerId = loggerConfiguration.LoggerId;
                //dbLoggerConfiguration.SiteId = loggerConfiguration.SiteId;
                //dbLoggerConfiguration.StartHour = loggerConfiguration.StartHour;
                //dbLoggerConfiguration.TelephoneNumber = loggerConfiguration.TelephoneNumber;
                //site.t_Logger_Configurations = dbLoggerConfiguration;
                _loggerConfigurationBL.InsertLoggerConfiguration(loggerConfiguration);
            }
            else
            {
                loggerConfiguration.ForwardFlow = dbLoggerConfiguration.ForwardFlow;
                loggerConfiguration.ReverseFlow = dbLoggerConfiguration.ReverseFlow;
                loggerConfiguration.Pressure1 = dbLoggerConfiguration.Pressure1;
                loggerConfiguration.Pressure2 = dbLoggerConfiguration.Pressure2;

                _loggerConfigurationBL.UpdateLoggerConfiguration(loggerConfiguration, dbLoggerConfiguration);
                //if (!string.IsNullOrEmpty(loggerConfiguration.LoggerId))
                //{
                //    site.t_Logger_Configurations = loggerConfiguration;
                //}
            }
            _siteBL.UpdateSite(site, dbSite);
            ntf.Text = "Đã sửa thông tin điểm lắp đặt.";
        }
    }

    protected void btnConfirmDelete_Click(object sender, EventArgs e)
    {
        var site = _siteBL.GetSite(cboSites.Text);
        if (site != null)
        {
            _siteBL.DeleteSite(site);
            ReBind();
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Đã xóa điểm lắp đặt.";
            SetEmpty();
            cboSites.Focus();
        }
    }

    private void ReBind()
    {
        SitesDataSource.DataBind();
        cboSites.DataBind();
    }

    private t_Sites GetSite()
    {
        t_Sites site = new t_Sites();
        site.SiteAliasName = txtAliasName.Text;
        site.ConsumerId = cboConsumers.Text;
        site.Description = txtDescription.Text;
        site.DisplayGroup = cboDisplayGroups.Text;
        
        site.CodeDma = RadComboBox1.Text;
        
        site.Latitude = nmrLatitude.Value;
        site.Location = txtLocation.Text;
        site.LoggerId = txtLoggerID.Text;
        if (string.IsNullOrEmpty(site.LoggerId))
        {
            site.LoggerId = null;
        }
        site.Longitude = nmrLongitude.Value;
        site.SiteId = cboSites.Text;
        site.StartDay = byte.Parse(cboStartDays.Text);
        site.Zoom = byte.Parse(cboZoomLevels.Text);
        site.MeterSerial = string.IsNullOrEmpty(cboMeterSerials.Text) ? null : cboMeterSerials.Text;
        site.TransmitterSerial = string.IsNullOrEmpty(cboTransmitterSerials.Text) ? null : cboTransmitterSerials.Text;
        site.LoggerSerial = string.IsNullOrEmpty(cboLoggerSerials.Text) ? null : cboLoggerSerials.Text;
        site.Status = string.IsNullOrEmpty(cboStatus.SelectedValue) ? null : cboStatus.SelectedValue;
        site.Availability = string.IsNullOrEmpty(cboAvailabilities.SelectedValue) ? null : cboAvailabilities.SelectedValue;
        site.MeterDateChanged = dtmMeterChanged.SelectedDate;
        site.TransmitterDateChanged = dtmTransmitterChanged.SelectedDate;
        site.LoggerDateChanged = dtmLoggerChanged.SelectedDate;
        site.Staffs = txtStaffs.Text;
        site.PipeSize = txtPipeSize.Text;
        site.LabelAnchorX = (int?)nmrLblAnchorX.Value;
        site.LabelAnchorY = (int?)nmrLblAnchorY.Value;
        return site;
    }

    private t_Logger_Configurations GetLoggerConfiguration()
    {
        t_Logger_Configurations loggerConfiguration = new t_Logger_Configurations();
        loggerConfiguration.LoggerId = txtLoggerID.Text;
        loggerConfiguration.SiteId = cboSites.Text;
        loggerConfiguration.StartHour = byte.Parse(cboStartHours.Text);
        loggerConfiguration.TelephoneNumber = txtLoggerPhoneNumber.Text;
        loggerConfiguration.TimeDelayAlarm = int.Parse(cboTimeDelayAlarm.Text);
        return loggerConfiguration;
    }

    private void SetEmpty()
    {
        txtAliasName.Text = string.Empty;
        cboConsumers.Text = string.Empty;
        txtDescription.Text = string.Empty;
        cboDisplayGroups.SelectedIndex = 0;
        nmrLatitude.Value = null;
        txtLocation.Text = string.Empty;
        txtLoggerID.Text = string.Empty;
        nmrLongitude.Value = null;
        cboSites.Text = string.Empty;
        cboStartDays.SelectedIndex = 0;
        cboZoomLevels.SelectedIndex = 0;
        cboStartHours.SelectedIndex = 0;
        cboAvailabilities.SelectedValue = null;
        cboStatus.SelectedValue = null;
        cboMeterSerials.Text = string.Empty;
        cboTransmitterSerials.Text = string.Empty;
        cboLoggerSerials.Text = string.Empty;
        dtmMeterChanged.SelectedDate = null;
        dtmTransmitterChanged.SelectedDate = null;
        dtmLoggerChanged.SelectedDate = null;
        txtStaffs.Text = string.Empty;
        txtPipeSize.Text = string.Empty;
        nmrLblAnchorX.Value = null;
        nmrLblAnchorY.Value = null;
        cboTimeDelayAlarm.SelectedValue = "30";
    }

    private void SetValues(t_Sites site)
    {
        txtAliasName.Text = site.SiteAliasName;
        cboConsumers.SelectedValue = site.ConsumerId;
        txtDescription.Text = site.Description;
        cboDisplayGroups.SelectedValue = site.DisplayGroup;
        RadComboBox1.SelectedValue = site.CodeDma;
        
        nmrLatitude.Value = site.Latitude;
        txtLocation.Text = site.Location;
        txtLoggerID.Text = site.LoggerId;
        nmrLongitude.Value = site.Longitude;
        cboSites.Text = site.SiteId;
        cboStartDays.SelectedIndex = site.StartDay - 1;
        cboZoomLevels.SelectedIndex = (byte)site.Zoom - 1;
        if (site.t_Logger_Configurations != null)
        {
            cboStartHours.SelectedIndex = (byte)site.t_Logger_Configurations.StartHour;
            txtLoggerPhoneNumber.Text = site.t_Logger_Configurations.TelephoneNumber;
            if (!string.IsNullOrEmpty(site.t_Logger_Configurations.TimeDelayAlarm.ToString()))
            {
                cboTimeDelayAlarm.SelectedIndex = (int)site.t_Logger_Configurations.TimeDelayAlarm;
            }
            else
            {
                cboTimeDelayAlarm.SelectedIndex = 0;
            }
        }
        else
        {
            cboStartHours.SelectedIndex = 0;
            txtLoggerPhoneNumber.Text = string.Empty;
        }
        cboMeterSerials.Text = site.MeterSerial;
        cboTransmitterSerials.Text = site.TransmitterSerial;
        cboLoggerSerials.Text = site.LoggerSerial;
        cboStatus.SelectedValue = site.Status;
        cboAvailabilities.SelectedValue = site.Availability;
        txtStaffs.Text = site.Staffs;
        txtPipeSize.Text = site.PipeSize;

        nmrLblAnchorX.Value = (double?)site.LabelAnchorX;
        nmrLblAnchorY.Value = (double?)site.LabelAnchorY;
        
        SetDateChanged();
    }

    private void SetDateChanged()
    {
        var meterHistory = _meterHistoryBL.GetLastMeterHistory(cboSites.Text);
        var transmitterHistory = _transmitterHistoryBL.GetLastTransmitterHistory(cboSites.Text);
        var loggerHistory = _loggerHistoryBL.GetLastLoggerHistory(cboSites.Text);
        if (meterHistory != null)
        {
            dtmMeterChanged.SelectedDate = meterHistory.DateChanged;
        }
        if (transmitterHistory != null)
        {
            dtmTransmitterChanged.SelectedDate = transmitterHistory.DateChanged;
        }
        if (loggerHistory != null)
        {
            dtmLoggerChanged.SelectedDate = loggerHistory.DateChanged;
        }
    }

    private bool IsInvalidInput()
    {
        if (string.IsNullOrEmpty(cboSites.Text))
        {
            ntf.Text = "Chưa nhập Mã vị trí (tag name).";
            return true;
        }
        else if (string.IsNullOrEmpty(txtAliasName.Text))
        {
            ntf.Text = "Chưa nhập alias name.";
            txtAliasName.Focus();
            return true;
        }
        return false;
    }

    protected void cboSites_SelectedIndexChanged(object sender, RadComboBoxSelectedIndexChangedEventArgs e)
    {
        string siteID = cboSites.Text;
        var site = _siteBL.GetSite(siteID);
        if (site != null)
        {
            SetValues(site);
        }
        else
        {
            txtLocation.Focus();
        }
    }
}