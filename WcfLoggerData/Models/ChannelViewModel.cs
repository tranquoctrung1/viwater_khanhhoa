using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class ChannelViewModel
    {
        private string siteId;
        private string channelId;

        private string channelName;

        private bool? press1;

        private bool? press2;

        private bool? thuan;

        private DateTime? timestamp;

        private DateTime? indexTimestamp;

        private double? val;

        private double? lastIndex;

        private string unit;

        private int status;

        private bool status1;

        private bool status2;

        private bool status3;

        private bool status4;

        private bool? displayOnLabel;

        [DataMember]
        public string SiteId
        {
            get
            {
                return this.siteId;
            }
            set
            {
                this.siteId = value;
            }
        }

        [DataMember]
        public string ChannelId
        {
            get
            {
                return this.channelId;
            }
            set
            {
                this.channelId = value;
            }
        }

        [DataMember]
        public string ChannelName
        {
            get
            {
                return this.channelName;
            }
            set
            {
                this.channelName = value;
            }
        }

        [DataMember]
        public bool? Flow
        {
            get
            {
                return this.thuan;
            }
            set
            {
                this.thuan = value;
            }
        }

        [DataMember]
        public DateTime? IndexTimestamp
        {
            get
            {
                return this.indexTimestamp;
            }
            set
            {
                this.indexTimestamp = value;
            }
        }

        [DataMember]
        public double? LastIndex
        {
            get
            {
                return this.lastIndex;
            }
            set
            {
                this.lastIndex = value;
            }
        }

        [DataMember]
        public bool? Press1
        {
            get
            {
                return this.press1;
            }
            set
            {
                this.press1 = value;
            }
        }

        [DataMember]
        public bool? Press2
        {
            get
            {
                return this.press2;
            }
            set
            {
                this.press2 = value;
            }
        }

        [DataMember]
        public int Status
        {
            get
            {
                return this.status;
            }
            set
            {
                this.status = value;
            }
        }

        [DataMember]
        public bool Status1
        {
            get
            {
                return this.status1;
            }
            set
            {
                this.status1 = value;
            }
        }

        [DataMember]
        public bool Status2
        {
            get
            {
                return this.status2;
            }
            set
            {
                this.status2 = value;
            }
        }

        [DataMember]
        public bool Status3
        {
            get
            {
                return this.status3;
            }
            set
            {
                this.status3 = value;
            }
        }

        [DataMember]
        public bool Status4
        {
            get
            {
                return this.status4;
            }
            set
            {
                this.status4 = value;
            }
        }

        [DataMember]
        public DateTime? Timestamp
        {
            get
            {
                return this.timestamp;
            }
            set
            {
                this.timestamp = value;
            }
        }

        [DataMember]
        public string Unit
        {
            get
            {
                return this.unit;
            }
            set
            {
                this.unit = value;
            }
        }

        [DataMember]
        public double? Value
        {
            get
            {
                return this.val;
            }
            set
            {
                this.val = value;
            }
        }

        [DataMember]
        public bool? DisplayOnLabel
        {
            get
            {
                return this.displayOnLabel;
            }
            set
            {
                this.displayOnLabel = value;
            }
        }
    }
}