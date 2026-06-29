using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class AlarmViewModel
    {
        string alarmTme;
        string entryTme;
        string id;
        string siteName;
        string descript;
        string priority;

        [DataMember]
        public string AlarmTme
        {
            get { return alarmTme; }
            set { alarmTme = value; }
        }

        [DataMember]
        public string EntryTme
        {
            get { return entryTme; }
            set { entryTme = value; }
        }

        [DataMember]
        public string Id
        {
            get { return id; }
            set { id = value; }
        }

        [DataMember]
        public string SiteName
        {
            get { return siteName; }
            set { siteName = value; }
        }

        [DataMember]
        public string Descript
        {
            get { return descript; }
            set { descript = value; }
        }

        [DataMember]
        public string Priority
        {
            get { return priority; }
            set { priority = value; }
        }
    }
}