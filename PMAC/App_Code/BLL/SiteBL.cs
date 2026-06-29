using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using PMAC.DAL;


namespace PMAC.BLL
{
    [DataObject]
    public class SiteBL : IDisposable
    {
        private bool disposedValue = false;
        private ISiteRepository siteRepository;

        public SiteBL()
        {
            this.siteRepository = new SiteRepository();
        }

        public SiteBL(ISiteRepository siteRepository)
        {
            this.siteRepository = siteRepository;
        }
    
        public t_Sites GetSite(string siteID)
        {
            return siteRepository.GetSite(siteID);
        }
        public t_chu_ky_dma GetDma(string CodeDma)
        {
            return siteRepository.GetDma(CodeDma);
        }
      

        public List<SiteViewModel> GetSiteByConds(List<string> listConsumers, List<string> listStatus, List<string> listAvailabilities, List<string> listLoggerModels)
        {
            return siteRepository.GetSiteByConds(listConsumers, listStatus, listAvailabilities, listLoggerModels);
        }


        public List<M_Sites_Group> GetSitesByDisplayGroupNew(string displayGroup)
        {
            return siteRepository.GetSitesByDisplayGroupNew(displayGroup);
        }
       
        [DataObjectMethod(DataObjectMethodType.Select,false)]
        public IEnumerable<t_Sites> GetSites()
        {
            return siteRepository.GetSites();
        }

 	[DataObjectMethod(DataObjectMethodType.Select,false)]
        public IEnumerable<t_Sites> GetSitesOutByConsumerId(string consumerId)
        {
            return siteRepository.GetSitesOutByConsumerId(consumerId);
        }
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public IEnumerable<t_DisplayGroups> GetDisplayGroup()
        {
            return siteRepository.GetGroups();          
        }
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public IEnumerable<t_Sites> GetSitesByCompany()
        {
            return siteRepository.GetSitesByCompany();
        }
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public IEnumerable<t_Sites> GetSitesByDisplayGroup(string displayGroup)
        {
            if (string.IsNullOrWhiteSpace(displayGroup))
            {
                return siteRepository.GetSites();
            }
            else
            {
                return siteRepository.GetSitesByDisplayGroup(displayGroup);
            }
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public IEnumerable<t_Sites> GetSitesByDisplayGroupDma(string displayGroup)
        {
            if (string.IsNullOrWhiteSpace(displayGroup))
            {
                return siteRepository.GetSites();
            }
            else
            {
                return siteRepository.GetSitesByDisplayGroupDma(displayGroup);
            }
        }
        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public IEnumerable<t_chu_ky_dma> GetChukyGroupDma(string CodeDma)
        {

            return siteRepository.GetChukyGroupDma(CodeDma);
           
        }
        public IEnumerable<t_Sites> GetSitesByConsumerID(string consumerID)
        {
            return siteRepository.GetSitesByConsumerId(consumerID);
        }

        public IEnumerable<t_Sites> GetSitesByStaffId(string staffId)
        {
            return siteRepository.GetSitesByStaffId(staffId);
        }

        public IEnumerable<t_Sites> GetSitesForMap()
        {
            return siteRepository.GetSitesForMap();
        }

        public IEnumerable<t_Sites> GetSitesForMapByConsumerID(string consumerID)
        {
            return siteRepository.GetSitesForMapByConsumerId(consumerID);
        }

        public IEnumerable<t_Sites> GetSitesForMapByStaffId(string staffId)
        {
            return siteRepository.GetSitesForMapByStaffId(staffId);
        }

        public void InsertSite(t_Sites site)
        {
            try
            {
                siteRepository.InsertSite(site);
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }

        public void InsertChukyDma(t_chu_ky_dma dma)
        {
            try
            {
                siteRepository.InsertChukyDma(dma);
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
                siteRepository.UpdateChukyDma(dma, origSite);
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
                siteRepository.UpdateSite(site, origSite);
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
                siteRepository.DeleteSite(site);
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
                siteRepository.DeleteChukyDma(machuky);
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }
        
        protected void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    siteRepository.Dispose();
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
            return siteRepository.GetSitesForMapCustom();
        }

        public IEnumerable<t_SiteCustomer> GetSitesForMapByConsumerIdCustom(string consumerID)
        {
            return siteRepository.GetSitesForMapByConsumerIdCustom(consumerID);
        }
        public IEnumerable<t_SiteCustomer> GetSitesForMapByStaffIdCustom(string staffId)
        {
            return siteRepository.GetSitesForMapByStaffIdCustom(staffId);
        }

    }
}
