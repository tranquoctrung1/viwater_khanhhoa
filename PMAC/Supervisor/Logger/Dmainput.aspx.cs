using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using PMAC.BLL;
using System.Configuration;
using Telerik.Web.UI;
//using Telerik.Web.UI.GridExcelBuilder;
using System.Data.SqlClient;

using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.html;
using iTextSharp.text.html.simpleparser;

using iTextSharp.text.pdf;

public partial class Supervisor_Logger_Dmainput : System.Web.UI.Page
{
    SiteBL _siteBL = new SiteBL();
    ComplexDataHelper _complexDataHelper = new ComplexDataHelper();
  
    protected void Page_Load(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = false;
    }
   
   
    protected void cboSites_SelectedIndexChanged(object sender, Telerik.Web.UI.RadComboBoxSelectedIndexChangedEventArgs e)
    {
      //  var site = _siteBL.GetSite(cboSites.SelectedValue);
        
       // SetEmpty();
    }
    protected void btnConfirmDelete_Click(object sender, EventArgs e)
    {
        DateTime startDate = (DateTime)myStart.SelectedDate;
        DateTime endDate = (DateTime)myEnd.SelectedDate;
        var codedma = cboSites.SelectedValue.TrimEnd();
        string str_startDate = startDate.ToString("dd-MM-yyyy");
        string str_endDate = endDate.ToString("dd-MM-yyyy");
        string ma_chu_ky = str_startDate + "to" + str_endDate + codedma;
        var dbDma = _siteBL.GetDma(ma_chu_ky.TrimEnd());
      //  var dma = GetchukyDma();
        if (dbDma != null)
        {
            _siteBL.DeleteChukyDma(dbDma);
            ReBind();
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Đã xóa chu kỳ DMA.";
            SetEmpty();
            
        }
    }
    private void SetEmpty()
    {
        txtinputgis.Text = string.Empty;
        // txtinputbilling.Text = lst.Sum(s => s.UseNumber).ToString();
        test2.Text = string.Empty;


        //tieu thu co dh va co hd- data billing
        txttieuthucdhchd.Text = string.Empty;

        //tieu thu khong dh, co hd
        txttieuthukcdhchd.Text = string.Empty;

        txttieuthucdhkchd.Text = string.Empty;
        txttieuthukcdhkchd.Text = string.Empty;
        txtthatthoatdakhacphuc.Text = string.Empty;


        //tieu thu hop phap co hoa don
        txttieuhuhpchd.Text = string.Empty;

        //tieu thu hop phap khong hoa don
        txttieuhuhpkchd.Text = string.Empty;

        //tieu thu hop phap
        txttieuthuhp.Text = string.Empty;

        txttieuthubhp.Text = string.Empty;
        txtsaisodh.Text = string.Empty;

        //that thoat thuong mai
        txtthatthoatthuongmai.Text = string.Empty;

        //that thoat nuoc
        txtthatthoatnuoc.Text = string.Empty;

        //that thoat co hoc
        txtthatthoatcohoc.Text = string.Empty;

        //that thoat nuoc chua khac phuc
        txtthatthoatchuakhacphuc.Text = string.Empty;

        //nuoc co doanh thu
        txtnuoccodoanhthu.Text = string.Empty;

        txtnuockhongdoanhthu.Text = string.Empty;

        //ty so that thoat
        txttyso.Text = string.Empty;

        txttysodoanhthu.Text = string.Empty;
    }
    protected void btnupdateinput_Click(object sender, EventArgs e)
    {
        if (test2.Text == "")
        {
            ntf.VisibleOnPageLoad = true;
            ntf.Text = "Chưa có dữ liệu DMA";
            myStart.Focus();
            return;
        }
        else
        {

            //tieu thu hop phap co hoa don
            txttieuhuhpchd.Text = (double.Parse(txttieuthucdhchd.Text) + double.Parse(txttieuthukcdhchd.Text)).ToString();

            //tieu thu hop phap khong hoa don
            txttieuhuhpkchd.Text = (double.Parse(txttieuthucdhkchd.Text) + double.Parse(txttieuthukcdhkchd.Text)).ToString();

            //tieu thu hop phap
            txttieuthuhp.Text = (double.Parse(txttieuhuhpchd.Text) + double.Parse(txttieuhuhpkchd.Text)).ToString();

            //that thoat thuong mai
            txtthatthoatthuongmai.Text = (double.Parse(txttieuthubhp.Text) + double.Parse(txtsaisodh.Text)).ToString();

            //that thoat nuoc
            txtthatthoatnuoc.Text = (double.Parse(test2.Text) - double.Parse(txttieuthuhp.Text)).ToString();

            //that thoat co hoc
            txtthatthoatcohoc.Text = (double.Parse(txtthatthoatnuoc.Text) - double.Parse(txtthatthoatthuongmai.Text) - double.Parse(txtthatthoatdakhacphuc.Text)).ToString();
            
            //that thoat chua khac phuc
            txtthatthoatchuakhacphuc.Text = (double.Parse(txtthatthoatcohoc.Text) - double.Parse(txtthatthoatdakhacphuc.Text)).ToString();
            
            //nuoc co doanh thu
            txtnuoccodoanhthu.Text = txttieuhuhpchd.Text;

            txtnuockhongdoanhthu.Text = (double.Parse(test2.Text) - double.Parse(txtnuoccodoanhthu.Text)).ToString();

            //ty so that thoat
            txttyso.Text = String.Format("{0:0.000}", (double.Parse(txtthatthoatcohoc.Text) / double.Parse(txtinputgis.Text)));

            txttysodoanhthu.Text = String.Format("{0:0.000}", ((double.Parse(txtthatthoatnuoc.Text) / double.Parse(test2.Text)) * 100)) + "%";

            ntf.Text = "Đã sửa cập nhật input DMA.";
        }

    }
    protected void btnView_Click(object sender, EventArgs e)
    {
    
            if (myStart.SelectedDate == null)
            {
                ntf.VisibleOnPageLoad = true;
                ntf.Text = "Chưa nhập ngày bắt đầu.";
                myStart.Focus();
                return;
            }
            if (myEnd.SelectedDate == null)
            {
                ntf.VisibleOnPageLoad = true;
                ntf.Text = "Chưa nhập ngày kết thúc.";
                myEnd.Focus();
                return;
            }
            if (txtngaychukyghi.Text == "0")
            {
                ntf.VisibleOnPageLoad = true;
                ntf.Text = "Chưa nhập ngày bắt đầu chu kỳ ghi.";
                txtngaychukyghi.Text = "";
                txtngaychukyghi.Focus();
                return;
            }

            
            DateTime startDate = (DateTime)myStart.SelectedDate;
            DateTime endDate = (DateTime)myEnd.SelectedDate;
            startDate = DateTime.Parse(startDate.ToString("yyyy-MM-dd"));
            endDate = DateTime.Parse(endDate.ToString("yyyy-MM-dd"));
           
            string str_startDate = startDate.ToString("dd-MM-yyyy");
            string str_endDate = endDate.ToString("dd-MM-yyyy");
            var codedma = cboSites.SelectedValue.TrimEnd();
            string ma_chu_ky = str_startDate + "to" + str_endDate+codedma;
            //kiem tra chu ky da ton tai 
            var dbDmaChuky = _siteBL.GetDma(ma_chu_ky.TrimEnd());
           
            if (dbDmaChuky == null)
            {
             RadAjaxLoadingPanel1.EnableViewState = true;
             RadAjaxLoadingPanel1.Visible = true;

            //lấy từ billing......................
           
            double? tieuthubhp = 0;
            double? saisodongho = 0;
            double? tieuthukcdhchd = 0;
            double? tieuthucdhkchd = 0;
            double? tieuthukcdhkchd = 0;
           // double? thatthoatchuakhacphuc = 0;
            double? thatthoatdakhacphuc = 0;
           
            double result = 0;
            //double input = 0;
            
                        List<ComplexDataViewModel> listReportDataViewModel = _complexDataHelper.GetDailyComplexDataDma(codedma, startDate, endDate);
                        double? input = listReportDataViewModel.Sum(d => d.Output);

                        //connect data billing

                        string connectionString = ConfigurationManager.ConnectionStrings["db"].ConnectionString;
                        using (SqlConnection connection = new SqlConnection(connectionString))
                        {

                            int ngaychuky = int.Parse(txtngaychukyghi.Text);
                            int startMonth = startDate.Month;
                            int endMonth = endDate.Month;
                            int startYear = startDate.Year;
                            int endYear = endDate.Year;
                            int totalMonth = (endYear - startYear) * 12 + (endMonth - startMonth) + 1;


                            if (totalMonth == 1)
                            {
                                int totalday_in_month = gettotalday_inmonth(startMonth - 1, startYear);
                                int totalDay = endDate.Day - startDate.Day + 1;
                                string cmdText3 = "select convert(float,sum([UseNumber])) as [UseNumber] from [zone]  where [zone]='" + codedma + "' and Month([Period]) ='" + startMonth + "' and Year([Period]) ='" + startYear + "' ";
                                SqlCommand cmd3 = new SqlCommand(cmdText3, connection);
                                connection.Open();
                                SqlDataReader rd3 = cmd3.ExecuteReader();
                                rd3.Read();
                                double? sumfirst = (double)rd3["UseNumber"];
                                double resultsumfirst = (double)(sumfirst / totalday_in_month) * totalDay;
                                result += resultsumfirst;
                                connection.Close();
                            }
                            else
                            {
                                for (int i = 0; i < totalMonth; i++)
                                {

                                    if (i == 0)
                                    {
                                        int totalDay = 1;
                                        int totalday_in_month = gettotalday_inmonth(startMonth, startYear);
                                        if (startDate.Day <= ngaychuky)
                                        {
                                            totalDay = ngaychuky - startDate.Day + 1;


                                        }
                                        else
                                        {
                                            totalDay = totalday_in_month - startDate.Day + ngaychuky;
                                        }
                                        string cmdText = "select convert(float,sum([UseNumber])) as [UseNumber] from [zone]  where [zone]='" + codedma + "' and Month([Period]) ='" + startMonth + "' and Year([Period]) ='" + startYear + "' ";
                                        SqlCommand cmd = new SqlCommand(cmdText, connection);
                                        connection.Open();
                                        SqlDataReader rd = cmd.ExecuteReader();
                                        rd.Read();
                                        double? sumfirst = (double)rd["UseNumber"];
                                        double resultsumfirst = (double)(sumfirst / totalday_in_month) * totalDay;
                                        result += resultsumfirst;
                                        connection.Close();
                                    }
                                    else
                                    {
                                        DateTime monthdate = startDate.AddMonths(i);
                                        int month = monthdate.Month;
                                        int year = monthdate.Year;
                                        int totalDay2 = 1;
                                        int totalday_in_month = gettotalday_inmonth(month - 1, year);
                                        if (month == endMonth)
                                        {
                                            if (endDate.Day >= ngaychuky)
                                            {
                                                totalDay2 = endDate.Day - ngaychuky;
                                            }
                                            else
                                            {
                                                totalDay2 = gettotalday_inmonth(endMonth - 1, year) - ngaychuky + endDate.Day;// 23-11->26-12
                                            }
                                        }
                                        else
                                        {

                                            totalDay2 = gettotalday_inmonth(month - 1, year);// 23-10->22-11

                                        }
                                        double sumfirst2 = 0;
                                        string cmdText2 = "select convert(float,sum([UseNumber])) as [UseNumber] from [zone] where [zone]='" + codedma + "' and Month([Period]) ='" + month + "' and Year([Period]) ='" + year + "' ";
                                        SqlCommand cmd2 = new SqlCommand(cmdText2, connection);
                                        connection.Open();
                                        SqlDataReader rd2 = cmd2.ExecuteReader();
                                        rd2.Read();
                                        sumfirst2 = (double)rd2["UseNumber"];
                                        double resultsumfirst2 = (double)(sumfirst2 / totalday_in_month) * totalDay2;
                                        result += resultsumfirst2;
                                        connection.Close();
                                    }

                                }//end for
                            }//end else

                        }//end using data billing
                
            //connect data gis
            List<datagis> listgis = new List<datagis>();
         string connectionStringgis = ConfigurationManager.ConnectionStrings["dbgis"].ConnectionString;
         using (SqlConnection connectiongis = new SqlConnection(connectionStringgis))
         {
             string cmdText = "select [zone],convert (float,[Length]) as [length] from zone where [zone]='"+codedma+"'";
             SqlCommand cmd = new SqlCommand(cmdText, connectiongis);

             connectiongis.Open();

             SqlDataReader rd = cmd.ExecuteReader();
             while (rd.Read())
             {
                 datagis g = new datagis();

                 g.zone = (string)rd["zone"];
                 g.length = (double)rd["length"];

                 listgis.Add(g);
             }

             connectiongis.Close();
         }//end using data gis

         txtinputgis.Text = listgis.Sum(g => g.length).ToString();
        // txtinputbilling.Text = lst.Sum(s => s.UseNumber).ToString();
         test2.Text = input.ToString();
            

         //tieu thu co dh va co hd- data billing
         txttieuthucdhchd.Text = result.ToString();

         //tieu thu khong dh, co hd
         txttieuthukcdhchd.Text = tieuthukcdhchd.ToString();

         txttieuthucdhkchd.Text = tieuthucdhkchd.ToString();
         txttieuthukcdhkchd.Text = tieuthukcdhkchd.ToString();
         txtthatthoatdakhacphuc.Text = thatthoatdakhacphuc.ToString();
        
                                   
         //tieu thu hop phap co hoa don
         txttieuhuhpchd.Text = (double.Parse(txttieuthucdhchd.Text) + double.Parse(txttieuthukcdhchd.Text)).ToString();
           
         //tieu thu hop phap khong hoa don
         txttieuhuhpkchd.Text = (double.Parse(txttieuthucdhkchd.Text) + double.Parse(txttieuthukcdhkchd.Text)).ToString();

         //tieu thu hop phap
         txttieuthuhp.Text = (double.Parse(txttieuhuhpchd.Text) + double.Parse(txttieuhuhpkchd.Text)).ToString();

         txttieuthubhp.Text = tieuthubhp.ToString();
         txtsaisodh.Text = saisodongho.ToString();
            
         //that thoat thuong mai
         txtthatthoatthuongmai.Text = (double.Parse(txttieuthubhp.Text) + double.Parse(txtsaisodh.Text)).ToString();

         //that thoat nuoc
         txtthatthoatnuoc.Text = (input - double.Parse(txttieuthuhp.Text)).ToString();

         //that thoat co hoc
         txtthatthoatcohoc.Text = (double.Parse(txtthatthoatnuoc.Text) - double.Parse(txtthatthoatthuongmai.Text)).ToString();

        //that thoat nuoc chua khac phuc
         txtthatthoatchuakhacphuc.Text = txtthatthoatcohoc.Text;

         //nuoc co doanh thu
         txtnuoccodoanhthu.Text = txttieuhuhpchd.Text;

         txtnuockhongdoanhthu.Text = (input - double.Parse(txtnuoccodoanhthu.Text)).ToString();

         //ty so that thoat
         txttyso.Text = String.Format("{0:0.000}", (double.Parse(txtthatthoatcohoc.Text) / double.Parse(txtinputgis.Text)));

         txttysodoanhthu.Text = String.Format("{0:0.000}", ((double.Parse(txtthatthoatnuoc.Text) / double.Parse(test2.Text)) * 100)) + "%";
        
          }
    else {
         txtinputgis.Text = dbDmaChuky.data_chieu_dai_ong.ToString();
        // txtinputbilling.Text = dbDmaChuky.data_tieu_thu_co_dh_co_hd.ToString();
         test2.Text = dbDmaChuky.datainput.ToString();
         txtngaychukyghi.Text = dbDmaChuky.data_ngay_bd_chu_ky.ToString();
         txttieuthuhp.Text = dbDmaChuky.data_tieu_thu_hop_phap.ToString();

         //tieu thu co dh va co hd- data billing
         txttieuthucdhchd.Text = dbDmaChuky.data_tieu_thu_co_dh_co_hd.ToString();

         txttieuthukcdhchd.Text = dbDmaChuky.data_tieu_thu_khong_dh_co_hd.ToString();

         txttieuthucdhkchd.Text = dbDmaChuky.data_tieu_thu_co_dh_khong_hd.ToString();

         txttieuthukcdhkchd.Text = dbDmaChuky.data_tieu_thu_khong_dh_khong_hd.ToString();

         txtthatthoatnuoc.Text = dbDmaChuky.data_that_thoat_nuoc.ToString();

         txttieuhuhpchd.Text = dbDmaChuky.data_tieu_thu_hop_phap_co_hd.ToString();

         txttieuhuhpkchd.Text = dbDmaChuky.data_tieu_thu_hop_phap_khong_hd.ToString();

         txttieuthubhp.Text = dbDmaChuky.data_tieu_thu_bat_hop_phap.ToString();

         txtsaisodh.Text = dbDmaChuky.data_sai_so_dh.ToString();

         txtthatthoatthuongmai.Text = dbDmaChuky.data_that_thoat_tm.ToString();

         txtthatthoatcohoc.Text = dbDmaChuky.data_that_thoat_co_hoc.ToString();

         txtthatthoatdakhacphuc.Text = dbDmaChuky.data_that_thoat_da_kp.ToString();

         txtthatthoatchuakhacphuc.Text = dbDmaChuky.data_that_thoat_chua_kp.ToString();

         txtnuoccodoanhthu.Text = dbDmaChuky.data_nuoc_co_doanh_thu.ToString();

         txtnuockhongdoanhthu.Text = dbDmaChuky.data_nuoc_khong_doanh_thu.ToString();

         txttyso.Text = dbDmaChuky.data_ty_so_that_thoat.ToString();

         txttysodoanhthu.Text = dbDmaChuky.data_ty_so_doanh_thu;

         myStart.SelectedDate = dbDmaChuky.startdate;
         myEnd.SelectedDate = dbDmaChuky.enddate;
        
     }//end else
            
    }
    protected void btnAdd_Click(object sender, EventArgs e)
    {
        ntf.VisibleOnPageLoad = true;
        bool invalid = IsInvalidInput();
        if (invalid)
        {
            return;
        }
        DateTime startDate = (DateTime)myStart.SelectedDate;
        DateTime endDate = (DateTime)myEnd.SelectedDate;
        var codedma = cboSites.SelectedValue.TrimEnd();
        string str_startDate = startDate.ToString("dd-MM-yyyy");
        string str_endDate = endDate.ToString("dd-MM-yyyy");
        string ma_chu_ky = str_startDate + "to" + str_endDate + codedma;
        var dbDma = _siteBL.GetDma(ma_chu_ky.TrimEnd());
        var dma = GetchukyDma();
      
        if (dbDma == null)
        {
           
           _siteBL.InsertChukyDma(dma);
          //  ReBind();
            ntf.Text = "Đã thêm mới Period DMA.";
        }
        else
        {
       
           _siteBL.UpdateChukyDma(dma, dbDma);
           ntf.Text = "Đã sửa thông tin theo Period DMA.";
        }
    }

    private int gettotalday_inmonth(int thang,int nam)
    {
        int songay=0;
        if (thang == 2)
        {
            if (((nam % 4 == 0) && (nam % 100 == 0)) || (nam % 400 == 0))
                songay = 29;
            else
                songay = 28;
        }
        else
        {
            if (thang == 1 || thang == 3 || thang == 5 || thang == 7 || thang == 8 || thang == 10 || thang == 12 || thang == 0)
                songay = 31;
            else
                songay = 30;
        }
        return songay;
      
    }
    private void ReBind()
    {
        DisplayGroupsDataSource.DataBind();
        cboSites.DataBind();
    }

    private bool IsInvalidInput()
    {
        if (string.IsNullOrEmpty(txtngaychukyghi.Text))
        {
            ntf.Text = "Chưa nhập ngày bắt đầu ghi.";
            txtngaychukyghi.Focus();
            return true;
        }
        else if (string.IsNullOrEmpty(test2.Text))
        {
            ntf.Text = "Chưa có dữ liệu DMA.";
            return true;
        }
        return false;
    }

    private t_chu_ky_dma GetchukyDma()
    {
        t_chu_ky_dma chuky = new t_chu_ky_dma();
        DateTime startDate = (DateTime)myStart.SelectedDate;
        DateTime endDate = (DateTime)myEnd.SelectedDate;
        var codedma = cboSites.SelectedValue.TrimEnd();
         string str_startDate = startDate.ToString("dd-MM-yyyy");
         string str_endDate = endDate.ToString("dd-MM-yyyy");

        chuky.ma_chu_ky = str_startDate + "to" + str_endDate+codedma;
        chuky.CodeDma = cboSites.SelectedValue.TrimEnd();

        chuky.startdate = (DateTime)myStart.SelectedDate;
        chuky.enddate = (DateTime)myEnd.SelectedDate;
        chuky.datainput = double.Parse(test2.Text);
        chuky.data_tieu_thu_hop_phap = double.Parse(txttieuthuhp.Text);
        chuky.data_that_thoat_nuoc = double.Parse(txtthatthoatnuoc.Text);
        chuky.data_tieu_thu_hop_phap_co_hd = double.Parse(txttieuhuhpchd.Text);
        chuky.data_tieu_thu_hop_phap_khong_hd = double.Parse(txttieuhuhpkchd.Text);
        chuky.data_that_thoat_tm = double.Parse(txtthatthoatthuongmai.Text);
        chuky.data_that_thoat_co_hoc = double.Parse(txtthatthoatcohoc.Text);
        chuky.data_that_thoat_da_kp = double.Parse(txtthatthoatdakhacphuc.Text);
        chuky.data_that_thoat_chua_kp = double.Parse(txtthatthoatchuakhacphuc.Text);
        
        chuky.data_tieu_thu_co_dh_co_hd = double.Parse(txttieuthucdhchd.Text);
        chuky.data_tieu_thu_khong_dh_co_hd = double.Parse(txttieuthukcdhchd.Text);
        chuky.data_tieu_thu_co_dh_khong_hd = double.Parse(txttieuthucdhkchd.Text);
        chuky.data_tieu_thu_khong_dh_khong_hd = double.Parse(txttieuthukcdhkchd.Text);
        chuky.data_tieu_thu_bat_hop_phap = double.Parse(txttieuthubhp.Text);
        chuky.data_sai_so_dh = double.Parse(txtsaisodh.Text);
        chuky.data_nuoc_co_doanh_thu = double.Parse(txtnuoccodoanhthu.Text);
        chuky.data_nuoc_khong_doanh_thu = double.Parse(txtnuockhongdoanhthu.Text);
        chuky.data_chieu_dai_ong = double.Parse(txtinputgis.Text);
        chuky.data_ty_so_that_thoat = txttyso.Text;
        chuky.data_ty_so_doanh_thu = txttysodoanhthu.Text;
        chuky.data_ngay_bd_chu_ky = int.Parse(txtngaychukyghi.Text);
 
        return chuky;
    }
    protected void btnExport_Click(object sender, EventArgs e)
    {
        Response.ContentType = "application/pdf";
        Response.AddHeader("content-disposition", "attachment;filename=TestPage.pdf");
        Response.Cache.SetCacheability(HttpCacheability.NoCache);
        StringWriter sw = new StringWriter();
        HtmlTextWriter hw = new HtmlTextWriter(sw);
        this.Page.RenderControl(hw);
        StringReader sr = new StringReader(sw.ToString());
        Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 100f, 0f);
        HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
        PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
        pdfDoc.Open();
        htmlparser.Parse(sr);
        pdfDoc.Close();
        Response.Write(pdfDoc);
        Response.End();
    }
  
    protected void cboSites_DataBound(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            cboSites.SelectedIndex = 0;
        }
    }
    //public class SiteViewModel1
    //{

    //    public string RouteName { get; set; }
    //    public double UseNumber { get; set; }
    //}
    public class datagis
    {
        public string zone { get; set; }
        public double length { get; set; }
        

    }
}