using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class SiteViewModel
    {
        private string siteId;

        private string displayGroup;

        private string location;

        private string loggerId;

        private double? latitude;

        private double? longitude;

        private int? labelAnchorX;

        private int? labelAnchorY;

        private double? index;

        private string role;

        private double? baseline;

        private string typeId;

        private string availability;

        private IEnumerable<ChannelViewModel> channels;

     
        [DataMember]
        public IEnumerable<ChannelViewModel> Channels
        {
            get
            {
                return this.channels;
            }
            set
            {
                this.channels = value;
            }
        }


        [DataMember]
        public string TypeId
        {
            get
            {
                return this.typeId;
            }
            set
            {
                this.typeId = value;
            }
        }

        [DataMember]
        public string DisplayGroup
        {
            get
            {
                return this.displayGroup;
            }
            set
            {
                this.displayGroup = value;
            }
        }

        [DataMember]
        public double? Index
        {
            get
            {
                return this.index;
            }
            set
            {
                this.index = value;
            }
        }

        [DataMember]
        public int? LabelAnchorX
        {
            get
            {
                return this.labelAnchorX;
            }
            set
            {
                this.labelAnchorX = value;
            }
        }

        [DataMember]
        public int? LabelAnchorY
        {
            get
            {
                return this.labelAnchorY;
            }
            set
            {
                this.labelAnchorY = value;
            }
        }

        [DataMember]
        public double? Latitude
        {
            get
            {
                return this.latitude;
            }
            set
            {
                this.latitude = value;
            }
        }

        [DataMember]
        public string Location
        {
            get
            {
                return this.location;
            }
            set
            {
                this.location = value;
            }
        }

        [DataMember]
        public string LoggerId
        {
            get
            {
                return this.loggerId;
            }
            set
            {
                this.loggerId = value;
            }
        }

        [DataMember]
        public double? Longitude
        {
            get
            {
                return this.longitude;
            }
            set
            {
                this.longitude = value;
            }
        }

        [DataMember]
        public string Role
        {
            get
            {
                return this.role;
            }
            set
            {
                this.role = value;
            }
        }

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
        public double? BaseLine
        {
            get
            {
                return this.baseline;
            }
            set
            {
                this.baseline = value;
            }
        }

        [DataMember]
        public string Availability
        {
            get
            {
                return this.availability;
            }
            set
            {
                this.availability = value;
            }
        }
    }
}