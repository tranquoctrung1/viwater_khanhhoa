using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;
using PMAC.DAL;

/// <summary>
/// Summary description for DisplayGroupDmaRepository
/// </summary>
namespace PMAC.DAL
{
    public class DisplayGroupDma : IDisposable, IDisplayGroupDma
    {
        private bool disposedValue = false;
        private DBEntities context = new DBEntities();
        public IEnumerable<t_DisplayDma> GetDisplayGroups()
        {
            return context.t_DisplayDma.OrderBy(g => g.CodeDma).ToList();
        }
        public t_DisplayDma GetDisplayGroup(string groupID)
        {
            return context.t_DisplayDma.SingleOrDefault(g => g.CodeDma == groupID);
        }

        public void InsertDisplayGroup(t_DisplayDma group)
        {
            try
            {
                context.t_DisplayDma.Add(group);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }

        public void UpdateDisplayGroup(t_DisplayDma group, t_DisplayDma origGroup)
        {
            try
            {
                context.t_DisplayDma.Attach(origGroup);
                origGroup.CodeDma = group.CodeDma;
                origGroup.NameDma = group.NameDma;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                //
                throw ex;
            }
        }

        public void DeleteDisplayGroup(t_DisplayDma group)
        {
            try
            {
                context.t_DisplayDma.Attach(group);
                context.t_DisplayDma.Remove(group);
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
    
    }
}