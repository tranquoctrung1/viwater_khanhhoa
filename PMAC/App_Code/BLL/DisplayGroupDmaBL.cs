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
    public class DisplayGroupDmaBL : IDisposable
    {
        private bool disposedValue = false;
        private IDisplayGroupDma displayGroupDma;

        public DisplayGroupDmaBL()
        {
            this.displayGroupDma = new DisplayGroupDma();
        }

        public DisplayGroupDmaBL(IDisplayGroupDma displayGroupDma)
        {
            this.displayGroupDma = displayGroupDma;
        }

        public t_DisplayDma GetDisplayGroup(string groupID)
        {
            return displayGroupDma.GetDisplayGroup(groupID);
        }

        [DataObjectMethod(DataObjectMethodType.Select, false)]
        public IEnumerable<t_DisplayDma> GetDisplayGroups()
        {
            return displayGroupDma.GetDisplayGroups();
        }

        public void InsertDisplayGroup(t_DisplayDma displayGroup)
        {
            try
            {
                displayGroupDma.InsertDisplayGroup(displayGroup);
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }

        public void UpdateDisplayGroup(t_DisplayDma displayGroup, t_DisplayDma origDisplayGroup)
        {
            try
            {
                displayGroupDma.UpdateDisplayGroup(displayGroup, origDisplayGroup);
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }

        public void DeleteDisplayGroup(t_DisplayDma displayGroup)
        {
            try
            {
                displayGroupDma.DeleteDisplayGroup(displayGroup);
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
                    displayGroupDma.Dispose();
                }
            }
            disposedValue = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
