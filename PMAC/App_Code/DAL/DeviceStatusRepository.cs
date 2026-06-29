using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;


namespace PMAC.DAL
{
    /// <summary>
    /// Summary description for DeviceStatusRepository
    /// </summary>
    public class DeviceStatusRepository : IDisposable, IDeviceStatusRepository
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

        public List<t_Device_Status> GetAllDeviceStatus()
        {
            return context.t_Device_Status.OrderBy(s => s.Status).ToList();
        }
    }
}