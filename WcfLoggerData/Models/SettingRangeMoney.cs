using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class SettingRangeMoney
    {
        DateTime timeStamp;
        int rangeMax;
        int rangeMin;
        double money;
        [DataMember]
        public DateTime UpdateAt
        {
            get { return timeStamp; }
            set { timeStamp = value; }
        }
        [DataMember]
        public int RangeMax
        {
            get { return rangeMax; }
            set { rangeMax = value; }
        }
        [DataMember]
        public int RangeMin
        {
            get { return rangeMin; }
            set { rangeMin = value; }
        }
        [DataMember]
        public double Money
        {
            get { return money; }
            set { money = value; }
        }
    }
}