using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.ULT;
using PMAC.BLL;


public partial class Supervisor_File_Transmitter : System.Web.UI.Page
{
    StringUT _stringUT = new StringUT();
    FileUT _fileUT = new FileUT();
    TransmitterFileBL _transmitterFileBL = new TransmitterFileBL();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string Transmitter = Request.QueryString["transmitter"];
            txtSerial.Text = Transmitter;
            BindFile();
        }
        lblMessage.Visible = false;
    }
    protected void asyncUpload_FileUploaded(object sender, Telerik.Web.UI.FileUploadedEventArgs e)
    {
        lblMessage.Visible = true;
        if (string.IsNullOrEmpty(txtSerial.Text))
        {
            lblMessage.Text = "Chưa nhập số seri bộ hiển thị.";
            txtSerial.Focus();
            return;
        }
        string targetFolder = asyncUpload.TargetFolder;
        string newName = "_" + txtSerial.Text + "_" + _stringUT.RemoveSign4VietnameseString(e.File.GetName());
        e.File.SaveAs(System.IO.Path.Combine(Server.MapPath(targetFolder), newName));

        var dbTransmitterFile = _transmitterFileBL.GetTransmitterFile(newName);
        t_Transmitter_Files transmitterFile = new t_Transmitter_Files();
        transmitterFile.FileName = newName;
        transmitterFile.MIMEType = e.File.ContentType;
        transmitterFile.Path = System.IO.Path.Combine(Server.MapPath(targetFolder), transmitterFile.FileName);
        transmitterFile.TransmitterSerial = txtSerial.Text;
        transmitterFile.Size = (int)e.File.ContentLength;
        transmitterFile.UploadDate = DateTime.Now;
        if (dbTransmitterFile != null)
        {
            try
            {
                _transmitterFileBL.UpdateTransmitterFile(transmitterFile, dbTransmitterFile);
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
                _transmitterFileBL.InsertTransmitterFile(transmitterFile);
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
        grv.DataSource = _transmitterFileBL.GetTransmitterFilesByTransmitterSerial(txtSerial.Text);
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
                var f = _transmitterFileBL.GetTransmitterFile(fileName);
                _transmitterFileBL.DeleteTransmitterFile(f);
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