using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class ValueDataChartOval
    {
        string namepath;
        string unit;
        double lastvalue;
        double basemax;
        double basemin;

        [DataMember]
        public string NamePath
        {
            get { return namepath; }
            set { namepath = value; }
        }
        [DataMember]
        public string Unit
        {
            get { return unit; }
            set { unit = value; }
        }
        [DataMember]
        public double Lastvalue
        {
            get { return lastvalue; }
            set { lastvalue = value; }
        }
        [DataMember]
        public double BaseMax
        {
            get { return basemax; }
            set { basemax = value; }
        }
        [DataMember]
        public double BaseMin
        {
            get { return basemin; }
            set { basemin = value; }
        }
    }
}