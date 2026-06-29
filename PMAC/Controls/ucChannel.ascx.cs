using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using PMAC.BLL;

public partial class Controls_ucChannel : System.Web.UI.UserControl
{
    ChannelConfigurationBL _channelConfigurationBL = new ChannelConfigurationBL();
    LoggerConfigurationBL _loggerConfigurationBL = new LoggerConfigurationBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        txtLoggerID.Text = Request.QueryString["loggerID"];
        txtSiteID.Text = Request.QueryString["siteID"];
        msg.Text = string.Empty;
    }

    protected void cboChannels_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        string channelID=cboChannels.Text;
        var channelConfiguration = _channelConfigurationBL.GetChannelConfiguration(channelID);
        if (channelConfiguration != null)
        {
            SetValues(channelConfiguration);
        }
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        var dbChannelConfiguration = _channelConfigurationBL.GetChannelConfiguration(cboChannels.Text);
        var channelConfiguration = GetChannelConfiguration();
        if (dbChannelConfiguration == null)
        {
            _channelConfigurationBL.InsertChannelConfiguration(channelConfiguration);
            msg.Text = "Đã thêm mới kênh đo.";
            ReBind();
        }
        else
        {
            _channelConfigurationBL.UpdateChannelConfiguration(channelConfiguration, dbChannelConfiguration);
            msg.Text = "Đã cập nhật kênh đo.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        var channelConfiguration = _channelConfigurationBL.GetChannelConfiguration(cboChannels.Text);
        if (channelConfiguration != null)
        {
            _channelConfigurationBL.DeleteChannelConfiguration(channelConfiguration);
            SetEmpty();
            ReBind();
            msg.Text = "Đã xóa kênh đo.";
        }
    }

    private void ReBind()
    {
        ChannelsDataSource.DataBind();
        cboChannels.DataBind();
    }

    private t_Channel_Configurations GetChannelConfiguration()
    {
        t_Channel_Configurations channelConfiguration = new t_Channel_Configurations();
        channelConfiguration.ChannelId = cboChannels.Text;
        channelConfiguration.ChannelName = txtName.Text;
        channelConfiguration.Description = txtDescription.Text;
        channelConfiguration.ForwardFlow = rdoForward.Checked;
        channelConfiguration.LoggerId = txtLoggerID.Text;
        channelConfiguration.Pressure1 = rdoPressure1.Checked;
        channelConfiguration.Pressure2 = rdoPressure2.Checked;
        channelConfiguration.ReverseFlow = rdoReverse.Checked;
        channelConfiguration.ChannelOther =rdokhac.Checked;
        channelConfiguration.Unit = cboUnits.Text;
        channelConfiguration.DisplayOnLabel = chkDisplayOnLabel.Checked;
        try
        {
            channelConfiguration.basemax =  double.Parse(txtBaseMax.Text);
        }
        catch(Exception ex)
        {
            channelConfiguration.basemax = null;
        }
        try
        {
            channelConfiguration.basemin = double.Parse(txtBaseMin.Text);
        }
        catch (Exception ex)
        {
            channelConfiguration.basemin = null;
        }
        
        channelConfiguration.t_Logger_Configurations = GetLoggerConfiguration();
        return channelConfiguration;
    }

    private t_Logger_Configurations GetLoggerConfiguration()
    {
        t_Logger_Configurations loggerConfiguration = new t_Logger_Configurations();
        loggerConfiguration.LoggerId = txtLoggerID.Text;
        loggerConfiguration.SiteId = txtSiteID.Text;
        loggerConfiguration.StartHour = byte.Parse(Request.QueryString["startHour"]);
        loggerConfiguration.TelephoneNumber = Request.QueryString["telNumer"];
        
        
        //byte channel = byte.Parse(cboChannels.Text.Split('_')[1]);
        //if (rdoForward.Checked)
        //{
        //    loggerConfiguration.ForwardFlow = channel;
        //}
        //if (rdoPressure1.Checked)
        //{
        //    loggerConfiguration.Pressure1 = channel;
        //}
        //if (rdoPressure2.Checked)
        //{
        //    loggerConfiguration.Pressure2 = channel;
        //}
        //if (rdoReverse.Checked)
        //{
        //    loggerConfiguration.ReverseFlow = channel;
        //}

        if (rdoForward.Checked)
        {
            loggerConfiguration.ForwardFlow = 3;
        }
        if (rdoPressure1.Checked)
        {
            loggerConfiguration.Pressure1 = 1;
        }
        if (rdoPressure2.Checked)
        {
            loggerConfiguration.Pressure2 = 2;
        }
        if (rdoReverse.Checked)
        {
            loggerConfiguration.ReverseFlow = 4;
        }
        if (rdokhac.Checked)
        {
            loggerConfiguration.ChannelOther = 5;
        }

        return loggerConfiguration;
    }

    private void SetValues(t_Channel_Configurations channelConfiguration)
    {
        cboChannels.Text = channelConfiguration.ChannelId;
        txtName.Text = channelConfiguration.ChannelName;
        cboUnits.SelectedValue = channelConfiguration.Unit;
        txtDescription.Text = channelConfiguration.Description;
        rdoForward.Checked = channelConfiguration.ForwardFlow ?? false;
        rdoPressure1.Checked = channelConfiguration.Pressure1 ?? false;
        rdoPressure2.Checked = channelConfiguration.Pressure2 ?? false;
        rdoReverse.Checked = channelConfiguration.ReverseFlow ?? false;
        rdokhac.Checked = channelConfiguration.ChannelOther ?? false;
        chkDisplayOnLabel.Checked = channelConfiguration.DisplayOnLabel ?? false;
        try
        {
            txtBaseMax.Text = channelConfiguration.basemax.ToString();
        }
        catch(Exception ex)
        {
            txtBaseMax.Text = "";
        }

        try
        {
            txtBaseMin.Text = channelConfiguration.basemin.ToString();
        }
        catch (Exception ex)
        {
            txtBaseMin.Text = "";
        }
    }

    private void SetEmpty()
    {
        cboChannels.Text = string.Empty;
        txtName.Text = string.Empty;
        cboUnits.SelectedIndex = 0;
        txtDescription.Text = string.Empty;
        rdoForward.Checked = false;
        rdoPressure1.Checked = false;
        rdoPressure2.Checked = false;
        rdoReverse.Checked = false;
        rdokhac.Checked = false;
        chkDisplayOnLabel.Checked = false;
        txtBaseMax.Text = string.Empty;
        txtBaseMin.Text = string.Empty;
    }
}