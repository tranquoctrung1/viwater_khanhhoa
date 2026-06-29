using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.ComponentModel;


namespace PMAC.DAL
{
    public interface IDisplayGroupDma : IDisposable
    {

        void DeleteDisplayGroup(t_DisplayDma group);

        t_DisplayDma GetDisplayGroup(string groupID);

        IEnumerable<t_DisplayDma> GetDisplayGroups();

        void InsertDisplayGroup(t_DisplayDma group);

        void UpdateDisplayGroup(t_DisplayDma group, t_DisplayDma origGroup);
    }
}