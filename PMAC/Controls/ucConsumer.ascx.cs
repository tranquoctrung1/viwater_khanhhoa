using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;


public partial class Controls_ucConsumer : System.Web.UI.UserControl
{
    ConsumerBL _consumerBL = new ConsumerBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboConsumers.Focus();
        }
        msg.Text = string.Empty;
    }

    protected void cboConsumers_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
        string consumerID = cboConsumers.Text;
        var consumer = _consumerBL.GetConsumer(consumerID);
        if (consumer != null)
        {
            SetValues(consumer);
        }
        txtDescription.Focus();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(cboConsumers.Text))
        {
            msg.Text = "Chưa nhập mã khách hàng.";
            return;
        }
        var consumer = GetConsumer();
        var dbConsumer = _consumerBL.GetConsumer(cboConsumers.Text);
        if (dbConsumer == null)
        {
            _consumerBL.InsertConsumer(consumer);
            msg.Text = "Đã thêm mới khách hàng.";
            ReBind();
        }
        else
        {
            _consumerBL.UpdateConsumer(consumer, dbConsumer);
            msg.Text = "Đã cập nhật khách hàng.";
        }
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(cboConsumers.Text))
        {
            msg.Text = "Chưa nhập mã khách hàng.";
            return;
        }

        var consumer = GetConsumer();
        if (consumer != null)
        {
            _consumerBL.DeleteConsumer(consumer);
            msg.Text = "Đã xóa khách hàng.";
            ReBind();
            SetEmpty();
        }
    }

    private void ReBind()
    {
        ConsumersDataSource.DataBind();
        cboConsumers.DataBind();
    }

    private t_Consumers GetConsumer()
    {
        t_Consumers consumer = new t_Consumers();
        consumer.ConsumerId = cboConsumers.Text;
        consumer.Description = txtDescription.Text;
        return consumer;
    }

    private void SetValues(t_Consumers consumer)
    {
        cboConsumers.Text = consumer.ConsumerId;
        txtDescription.Text = consumer.Description;
    }

    private void SetEmpty()
    {
        cboConsumers.Text = string.Empty;
        txtDescription.Text = string.Empty;
    }
}