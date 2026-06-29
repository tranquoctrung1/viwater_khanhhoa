using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

using PMAC.DAL;

namespace PMAC.DAL
{
    /// <summary>
    /// Summary description for ISiteRepository
    /// </summary>
    public interface ISiteRepository : IDisposable
    {
        void DeleteSite(t_Sites Site);
        void DeleteChukyDma(t_chu_ky_dma machuky);

        t_Sites GetSite(string siteID);
        t_chu_ky_dma GetDma(string CodeDma);

        List<M_Sites_Group> GetSitesByDisplayGroupNew(string displayGroup);
IEnumerable<t_Sites> GetSitesOutByConsumerId(string consumerId);

        IEnumerable<t_Sites> GetSites();
        
        IEnumerable<t_DisplayGroups> GetGroups();
        IEnumerable<t_Sites> GetSitesByCompany();
        List<SiteViewModel> GetSiteByConds(List<string> listConsumers, List<string> listStatus, List<string> listAvailabilities, List<string> listLoggerModels);

        IEnumerable<t_Sites> GetSitesByDisplayGroup(string displayGroup);
       
        IEnumerable<t_Sites> GetSitesByDisplayGroupDma(string displayGroup);
        IEnumerable<t_chu_ky_dma> GetChukyGroupDma(string CodeDma);

        IEnumerable<t_Sites> GetSitesByConsumerId(string consumerId);

        IEnumerable<t_Sites> GetSitesByStaffId(string staffId);

        IEnumerable<t_Sites> GetSitesForMap();

        IEnumerable<t_Sites> GetSitesForMapByConsumerId(string consumerId);

        IEnumerable<t_Sites> GetSitesForMapByStaffId(string staffId);
        IEnumerable<t_SiteCustomer> GetSitesForMapCustom();
        IEnumerable<t_SiteCustomer> GetSitesForMapByConsumerIdCustom(string consumerId);
        IEnumerable<t_SiteCustomer> GetSitesForMapByStaffIdCustom(string staffId);

        void InsertSite(t_Sites Site);
        void InsertChukyDma(t_chu_ky_dma Dma);

        void UpdateSite(t_Sites Site, t_Sites origSite);
        void UpdateChukyDma(t_chu_ky_dma Dma, t_chu_ky_dma origSite);
    }
}