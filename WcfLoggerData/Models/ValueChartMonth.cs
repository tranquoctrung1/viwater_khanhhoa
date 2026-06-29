using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class ValueChartMonth
    {
        string timeStamp;
        double val;
        double income;
        [DataMember]
        public string TimeStamp
        {
            get { return timeStamp; }
            set { timeStamp = value; }
        }
        [DataMember]
        public double Value
        {
            get { return val; }
            set { val = value; }
        }
        [DataMember]
        public double Income
        {
            get { return income; }
            set { income = value; }
        }
    }
}