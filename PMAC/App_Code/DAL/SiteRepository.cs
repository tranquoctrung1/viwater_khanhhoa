using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PMAC.DAL;
using System.Data.SqlClient;


namespace PMAC.DAL
{
    /// <summary>
    /// Summary description for SiteRepository
    /// </summary>
    public class SiteRepository : IDisposable, ISiteRepository
    {
        private bool disposedValue = false;
        private DBEntities context = new DBEntities();

        public IEnumerable<t_Sites> GetSites()
        {
            return context.t_Sites.OrderBy(s => s.SiteId).ToList();
        }
        public IEnumerable<t_DisplayGroups> GetGroups()
        {
            return context.t_DisplayGroups.OrderBy(d => d.Group).ToList(); 
        }
        public IEnumerable<t_Sites> GetSitesByCompany()
        {
            return context.t_Sites.Where(s => s.LoggerId == "79200" || s.LoggerId == "79201" || s.LoggerId == "79545").OrderBy(s => s.SiteId).ToList();
        }
        public List<M_Sites_Group> GetSitesByDisplayGroupNew(string displayGroup)
        {  
            var x= from c in context.t_Sites.Where(s => s.DisplayGroup == displayGroup)

                   select new M_Sites_Group
                   {
                       SiteID = c.SiteId,
                       SiteAliasName = c.SiteAliasName,
                       Location = c.Location,
                       DisplayGroup = c.DisplayGroup                      
                   };
            return x.ToList();
           // return context.t_Sites.Where(s => s.DisplayGroup == displayGroup).OrderBy(s => s.SiteId).ToList();
        }
 public IEnumerable<t_Sites> GetSitesOutByConsumerId(string consumerId)
        {
            return context.t_Sites.Where(s => s.Description == consumerId).OrderBy(s => s.SiteId).ToList();
        }
        public IEnumerable<t_Sites> GetSitesByDisplayGroup(string displayGroup)
        {
            return context.t_Sites.Where(s => s.DisplayGroup == displayGroup).OrderBy(s => s.SiteId).ToList();
        }
        public IEnumerable<t_Sites> GetSitesByDisplayGroupDma(string displayGroup)
        {
            return context.t_Sites.Where(s => s.CodeDma == displayGroup).OrderBy(s => s.SiteId).ToList();
        }
        public List<SiteViewModel> GetSiteByConds(List<string> listConsumers, List<string> listStatus, List<string> listAvailabilities, List<string> listLoggerModels)
        {
            return (from s in context.t_Sites
                    join m in context.t_Meters on s.MeterSerial equals m.Serial into sm
                    where listConsumers.Contains(s.ConsumerId ?? string.Empty)
                    && listStatus.Contains(s.Status ?? string.Empty)
                    && listAvailabilities.Contains(s.Availability ?? string.Empty)
                    && listLoggerModels.Contains(s.t_Loggers.Model ?? string.Empty)
                    orderby s.SiteId
                    from m in sm.DefaultIfEmpty()
                    select new SiteViewModel
                    {
                        SiteID = s.SiteId,
                        SiteAliasName = s.SiteAliasName,
                        Location = s.Location,
                        MeterSerial = s.MeterSerial,
                        MeterMarks = m.Marks,
                        MeterSize = m.Size,
                        TransmitterSerial = s.TransmitterSerial,
                        LoggerSerial = s.LoggerSerial,
                        AccreditationDocument = m.AccreditationDocument,
                        ConsumerID = s.ConsumerId,
                        SiteStatus = s.Status,
                        SiteAvailability = s.Availability,
                        Description = s.Description,
                        PipeSize = s.PipeSize,
                        LabelAnchorX = s.LabelAnchorX,
                        LabelAnchorY = s.LabelAnchorY
                    }).ToList();
        }

        public IEnumerable<t_Sites> GetSitesByConsumerId(string consumerId)
        {
            return context.t_Sites.Where(s => s.ConsumerId == consumerId).OrderBy(s => s.SiteId).ToList();
        }

        public IEnumerable<t_Sites> GetSitesByStaffId(string staffId)
        {
            return context.t_Sites.Where(s => s.Staffs.Contains(staffId)).ToList();
        }

        public IEnumerable<t_Sites> GetSitesForMap()
        {
            return context.t_Sites.Where(s => s.Latitude != null && s.Longitude != null && !string.IsNullOrEmpty(s.SiteAliasName)).ToList();
        }

        public IEnumerable<t_Sites> GetSitesForMapByConsumerId(string consumerId)
        {
            return context.t_Sites.Where(s => s.Latitude != null && s.Longitude != null && s.ConsumerId == consumerId && !string.IsNullOrEmpty(s.SiteAliasName)).ToList();
        }

        public IEnumerable<t_Sites> GetSitesForMapByStaffId(string staffId)
        {
            return context.t_Sites.Where(s => s.Latitude != null && s.Longitude != null && s.Staffs.Contains(staffId) && !string.IsNullOrEmpty(s.SiteAliasName)).ToList();
        }

        public t_Sites GetSite(string siteID)
        {
            return context.t_Sites.SingleOrDefault(s => s.SiteId == siteID);
        }
        public t_chu_ky_dma GetDma(string CodeDma)
        {
            return context.t_chu_ky_dma.SingleOrDefault(s => s.ma_chu_ky == CodeDma);
        }
        public IEnumerable<t_chu_ky_dma> GetChukyGroupDma(string CodeDma)
        {
            return context.t_chu_ky_dma.Where(s => s.CodeDma == CodeDma).ToList();
        }

        public void InsertChukyDma(t_chu_ky_dma dma)
        {
            try
            {
               
                context.t_chu_ky_dma.Add(dma);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }
        public void UpdateChukyDma(t_chu_ky_dma dma, t_chu_ky_dma origSite)
        {
            try
            {
                context.t_chu_ky_dma.Attach(origSite);
                origSite.ma_chu_ky = dma.ma_chu_ky;
                origSite.CodeDma = dma.CodeDma;
                origSite.startdate = dma.startdate;
                origSite.enddate = dma.enddate;
                origSite.datainput = dma.datainput;
                origSite.data_tieu_thu_hop_phap = dma.data_tieu_thu_hop_phap;
                origSite.data_that_thoat_nuoc = dma.data_that_thoat_nuoc;
                origSite.data_tieu_thu_hop_phap_co_hd = dma.data_tieu_thu_hop_phap_co_hd;
                origSite.data_tieu_thu_hop_phap_khong_hd = dma.data_tieu_thu_hop_phap_khong_hd;
                origSite.data_that_thoat_tm = dma.data_that_thoat_tm;
                origSite.data_that_thoat_co_hoc = dma.data_that_thoat_co_hoc;
                origSite.data_that_thoat_da_kp = dma.data_that_thoat_da_kp;
                origSite.data_that_thoat_chua_kp = dma.data_that_thoat_chua_kp;
                origSite.data_tieu_thu_co_dh_co_hd = dma.data_tieu_thu_co_dh_co_hd;
                origSite.data_tieu_thu_khong_dh_co_hd = dma.data_tieu_thu_khong_dh_co_hd;
                origSite.data_tieu_thu_co_dh_khong_hd = dma.data_tieu_thu_co_dh_khong_hd;
                origSite.data_tieu_thu_khong_dh_khong_hd = dma.data_tieu_thu_khong_dh_khong_hd;
                origSite.data_tieu_thu_bat_hop_phap = dma.data_tieu_thu_bat_hop_phap;
                origSite.data_sai_so_dh = dma.data_sai_so_dh;
                origSite.data_nuoc_khong_doanh_thu = dma.data_nuoc_khong_doanh_thu;
                origSite.data_chieu_dai_ong = dma.data_chieu_dai_ong;
                origSite.data_ty_so_that_thoat = dma.data_ty_so_that_thoat;
                origSite.data_ty_so_doanh_thu = dma.data_ty_so_doanh_thu;
                origSite.data_ngay_bd_chu_ky = dma.data_ngay_bd_chu_ky;
                
                context.SaveChanges();

              
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }
        public void InsertSite(t_Sites site)
        {
            try
            {
                site.LabelLat = site.Latitude;
                site.LabelLng = site.Longitude;
                site.LabelAnchorX = 15;
                site.LabelAnchorY = 0;
                context.t_Sites.Add(site);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }

        public void UpdateSite(t_Sites site, t_Sites origSite)
        {
            try
            {
                context.t_Sites.Attach(origSite);
                origSite.SiteId = site.SiteId;
                origSite.SiteAliasName = site.SiteAliasName;
                origSite.ConsumerId = site.ConsumerId;
                origSite.DisplayGroup = site.DisplayGroup;
                origSite.CodeDma = site.CodeDma;
                origSite.Latitude = site.Latitude;
                origSite.Location = site.Location;
                origSite.LoggerId = site.LoggerId;
                origSite.Longitude = site.Longitude;
                origSite.StartDay = site.StartDay;
                origSite.Zoom = site.Zoom;
                origSite.Description = site.Description;
                origSite.MeterSerial = site.MeterSerial;
                origSite.TransmitterSerial = site.TransmitterSerial;
                origSite.LoggerSerial = site.LoggerSerial;
                origSite.Status = site.Status;
                origSite.Availability = site.Availability;
                origSite.Staffs = site.Staffs;
                origSite.PipeSize = site.PipeSize;
                origSite.LabelAnchorX = site.LabelAnchorX;
                origSite.LabelAnchorY = site.LabelAnchorY;
                
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }
        public void DeleteChukyDma(t_chu_ky_dma machuky)
        {
            try
            {


                context.t_chu_ky_dma.Attach(machuky);
                context.t_chu_ky_dma.Remove(machuky);

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }
        public void DeleteSite(t_Sites site)
        {
            try
            {
                //var list1 = context.t_Data_Complexes.Where(d => d.LoggerId == site.LoggerId).ToList();
                //.ForEach(context.t_Data_Complexes.Remove);
                //foreach (var item in list1)
                //{
                    //context.t_Data_Complexes.Remove(item);
               // }
                context.Database.ExecuteSqlCommand("exec delete_site @LoggerId", new SqlParameter("@LoggerId", site.LoggerId));
                    
                var list2 = context.t_Channel_Configurations.Where(c => c.LoggerId == site.LoggerId).ToList();
                //.ForEach(context.t_Channel_Configurations.Remove);
                foreach (var item in list2)
                {
                    context.Database.ExecuteSqlCommand("exec p_Drop_Data_Table @channelId", new SqlParameter("channelId", item.ChannelId));
                    context.t_Channel_Configurations.Remove(item);
                }
                var list3 = context.t_Logger_Configurations.Where(c => c.LoggerId == site.LoggerId).ToList();
                //.ForEach(context.t_Logger_Configurations.Remove);
                foreach (var item in list3)
                {
                    context.t_Logger_Configurations.Remove(item);
                }

                context.t_Sites.Attach(site);
                context.t_Sites.Remove(site);

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }

        protected void Dispose(bool isDisposing)
        {
            if (!this.disposedValue)
            {
                if (isDisposing)
                {
                    context.Dispose();
                }
            }
            disposedValue = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public IEnumerable<t_SiteCustomer> GetSitesForMapCustom()
        {
            var result = (from s in context.t_Sites
                          join td in context.t_DisplayGroups on s.DisplayGroup equals td.Group
                          where s.Latitude != null && s.Longitude != null && !string.IsNullOrEmpty(s.LoggerId) && s.t_Logger_Configurations != null
                          select new t_SiteCustomer
                          {
                              SiteId = s.SiteId,
                              SiteAliasName = s.SiteAliasName,
                              Location = s.Location,
                              Latitude = (double)s.Latitude,
                              Longitude = (double)s.Longitude,
                              LoggerId = s.LoggerId,
                              LabelAnchorX = s.LabelAnchorX,
                              LabelAnchorY = s.LabelAnchorY,
                              DisplayGroup = td.Group,
                              Name = td.Name
                          }
                         ).ToList();

            return result;
        }

        public IEnumerable<t_SiteCustomer> GetSitesForMapByConsumerIdCustom(string consumerId)
        {
            var result = (from s in context.t_Sites
                          join td in context.t_DisplayGroups on s.DisplayGroup equals td.Group
                          where s.Latitude != null && s.Longitude != null && s.ConsumerId == consumerId && !string.IsNullOrEmpty(s.LoggerId) && s.t_Logger_Configurations != null
                          select new t_SiteCustomer
                          {
                              SiteId = s.SiteId,
                              SiteAliasName = s.SiteAliasName,
                              Location = s.Location,
                              Latitude = (double)s.Latitude,
                              Longitude = (double)s.Longitude,
                              LoggerId = s.LoggerId,
                              LabelAnchorX = s.LabelAnchorX,
                              LabelAnchorY = s.LabelAnchorY,
                              DisplayGroup = s.DisplayGroup,
                              Name = td.Name
                          }
                       ).ToList();

            return result;
        }

        public IEnumerable<t_SiteCustomer> GetSitesForMapByStaffIdCustom(string staffId)
        {
            var result = (from s in context.t_Sites
                          join td in context.t_DisplayGroups on s.DisplayGroup equals td.Group
                          where s.Latitude != null && s.Longitude != null && s.Staffs.Contains(staffId) && !string.IsNullOrEmpty(s.LoggerId) && s.t_Logger_Configurations != null
                          select new t_SiteCustomer
                          {
                              SiteId = s.SiteId,
                              SiteAliasName = s.SiteAliasName,
                              Location = s.Location,
                              Latitude = (double)s.Latitude,
                              Longitude = (double)s.Longitude,
                              LoggerId = s.LoggerId,
                              LabelAnchorX = s.LabelAnchorX,
                              LabelAnchorY = s.LabelAnchorY,
                              DisplayGroup = td.Group,
                              Name = td.Name
                          }
                        ).ToList();

            return result;
        }


    }
}