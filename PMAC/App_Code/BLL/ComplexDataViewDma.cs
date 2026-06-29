using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PMAC.BLL
{
    /// <summary>
    /// Summary description for DailyComplexDataViewModel
    /// </summary>
    public class ComplexDataViewDma
    {
        public string ma_chu_ky { get; set; }
        public string CodeDma { get; set; }
        public Nullable<double> datainput { get; set; }
        public Nullable<double> data_tieu_thu_hop_phap { get; set; }
        public Nullable<double> data_that_thoat_nuoc { get; set; }
        public Nullable<double> data_tieu_thu_hop_phap_co_hd { get; set; }
        public Nullable<double> data_tieu_thu_hop_phap_khong_hd { get; set; }
        public Nullable<double> data_that_thoat_tm { get; set; }
        public Nullable<double> data_that_thoat_co_hoc { get; set; }
        public Nullable<double> data_tieu_thu_co_dh_co_hd { get; set; }
        public Nullable<double> data_tieu_thu_khong_dh_co_hd { get; set; }
        public Nullable<double> data_tieu_thu_co_dh_khong_hd { get; set; }
        public Nullable<double> data_tieu_thu_khong_dh_khong_hd { get; set; }
        public Nullable<double> data_tieu_thu_bat_hop_phap { get; set; }
        public Nullable<double> data_sai_so_dh { get; set; }
        public Nullable<double> data_nuoc_co_doanh_thu { get; set; }
        public Nullable<double> data_nuoc_khong_doanh_thu { get; set; }
        public Nullable<double> data_chieu_dai_ong { get; set; }
        public string data_ty_so_that_thoat { get; set; }
        public string data_ty_so_doanh_thu { get; set; }
        public Nullable<double> data_that_thoat_chua_kp { get; set; }
        public Nullable<double> data_that_thoat_da_kp { get; set; }
        public Nullable<int> data_ngay_bd_chu_ky { get; set; }
    }
}