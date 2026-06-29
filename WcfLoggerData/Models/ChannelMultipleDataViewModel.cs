using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class ChannelMultipleDataViewModel
    {
        private DateTime timestamp;

        private List<double?> val;

        [DataMember]
        public DateTime Timestamp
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
        public List<double?> Values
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

        public ChannelMultipleDataViewModel()
        {
        }
    }
}