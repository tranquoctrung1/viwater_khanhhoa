using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.ULT;
using PMAC.BLL;


public partial class Supervisor_File_Logger : System.Web.UI.Page
{
    StringUT _stringUT = new StringUT();
    FileUT _fileUT = new FileUT();
    LoggerFileBL _loggerFileBL = new LoggerFileBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string logger = Request.QueryString["logger"];
            txtSerial.Text = logger;
            BindFile();
        }
        lblMessage.Visible = false;
    }
    protected void asyncUpload_FileUploaded(object sender, Telerik.Web.UI.FileUploadedEventArgs e)
    {
        lblMessage.Visible = true;
        if (string.IsNullOrEmpty(txtSerial.Text))
        {
            lblMessage.Text = "Chưa nhập số seri logger.";
            txtSerial.Focus();
            return;
        }
        string targetFolder = asyncUpload.TargetFolder;
        string newName = "_" + txtSerial.Text + "_" + _stringUT.RemoveSign4VietnameseString(e.File.GetName());
        e.File.SaveAs(System.IO.Path.Combine(Server.MapPath(targetFolder), newName));

        var dbLoggerFile = _loggerFileBL.GetLoggerFile(newName);
        t_Logger_Files loggerFile = new t_Logger_Files();
        loggerFile.FileName = newName;
        loggerFile.MIMEType = e.File.ContentType;
        loggerFile.Path = System.IO.Path.Combine(Server.MapPath(targetFolder), loggerFile.FileName);
        loggerFile.LoggerSerial = txtSerial.Text;
        loggerFile.Size = (int)e.File.ContentLength;
        loggerFile.UploadDate = DateTime.Now;
        if (dbLoggerFile != null)
        {
            try
            {
                _loggerFileBL.UpdateLoggerFile(loggerFile, dbLoggerFile);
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
                _loggerFileBL.InsertLoggerFile(loggerFile);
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
        grv.DataSource = _loggerFileBL.GetLoggerFilesByLoggerSerial(txtSerial.Text);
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
                var f = _loggerFileBL.GetLoggerFile(fileName);
                _loggerFileBL.DeleteLoggerFile(f);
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