using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.ULT;
using PMAC.BLL;


public partial class Supervisor_File_Meter : System.Web.UI.Page
{
    StringUT _stringUT = new StringUT();
    FileUT _fileUT = new FileUT();
    MeterFileBL _meterFileBL = new MeterFileBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string meter = Request.QueryString["meter"];
            txtSerial.Text = meter;
            BindFile();
        }
        lblMessage.Visible = false;
    }
    protected void asyncUpload_FileUploaded(object sender, Telerik.Web.UI.FileUploadedEventArgs e)
    {
        lblMessage.Visible = true;
        if (string.IsNullOrEmpty(txtSerial.Text))
        {
            lblMessage.Text = "Chưa nhập số seri đồng hồ.";
            txtSerial.Focus();
            return;
        }
        string targetFolder = asyncUpload.TargetFolder;
        string newName = "_" + txtSerial.Text + "_" + _stringUT.RemoveSign4VietnameseString(e.File.GetName());
        e.File.SaveAs(System.IO.Path.Combine(Server.MapPath(targetFolder), newName));

        var dbMeterFile = _meterFileBL.GetMeterFile(newName);
        t_Meter_Files meterFile = new t_Meter_Files();
        meterFile.FileName = newName;
        meterFile.MIMEType = e.File.ContentType;
        meterFile.Path = System.IO.Path.Combine(Server.MapPath(targetFolder), meterFile.FileName);
        meterFile.MeterSerial = txtSerial.Text;
        meterFile.Size = (int)e.File.ContentLength;
        meterFile.UploadDate = DateTime.Now;
        if (dbMeterFile != null)
        {
            try
            {
                _meterFileBL.UpdateMeterFile(meterFile, dbMeterFile);
                lblMessage.Text = "Đã upload file mới.";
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
                _meterFileBL.InsertMeterFile(meterFile);
                lblMessage.Text = "Đã upload file.";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
                //throw;
            }
        }
        BindFile();
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        List<string> listFiles = GetFiles();
        if (listFiles.Count == 0)
        {
            return;
        }
        string folder = Server.MapPath(asyncUpload.TargetFolder);
        _fileUT.DownloadMultiFiles(txtSerial.Text, listFiles, folder, Response);
    }

    private List<string> GetFiles()
    {
        List<string> listFiles = new List<string>();
        foreach (Telerik.Web.UI.GridDataItem row in grv.SelectedItems)
        {
            listFiles.Add(row["FileName"].Text);
        }
        return listFiles;
    }

    private void BindFile()
    {
        grv.DataSource = _meterFileBL.GetMeterFilesByMeterSerial(txtSerial.Text);
        grv.DataBind();
    }

    protected void btnDelete_Click(object sender, EventArgs e)
    {
        lblMessage.Visible = true;
        string folder = asyncUpload.TargetFolder;
        List<string> listFiles = GetFiles();
        if (listFiles.Count == 0)
        {
            lblMessage.Text = "Không có file hoặc chưa chọn file.";
            return;
        }
        _fileUT.DeleteFiles(folder, listFiles);
        try
        {
            foreach (var fileName in listFiles)
            {
                var f = _meterFileBL.GetMeterFile(fileName);
                _meterFileBL.DeleteMeterFile(f);
            }
            lblMessage.Text = "Đã xóa file.";
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Lỗi: " + ex.Message;
            //throw;
        }
        BindFile();
    }
}