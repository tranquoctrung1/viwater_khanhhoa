using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace PMAC.DAL
{
/// <summary>
/// Summary description for SiteStatusRepository
/// </summary>
    public class SiteStatusRepository : IDisposable, ISiteStatusRepository
    {
        private bool disposedValue = false;
        private DBEntities context = new DBEntities();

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

        public IEnumerable<t_Site_Status> GetAllSiteStatus()
        {
            return context.t_Site_Status.OrderBy(s => s.Status).ToList();
        }

        public IEnumerable<t_Site_Status> GetAllSiteStatusForApp()
        {
            var listDB = context.t_Site_Status.Where(x => x.Language == "vi").OrderBy(s => s.Status).ToList();
            return listDB;
        }
    }
}