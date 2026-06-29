using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class ValueSiteInit
    {
        string namepath;
        string channelid;
        string unit;
        string loggerId;
        double lastvalue;
        double basemax;
        double basemin;
        double lat;
        double log;


        [DataMember]
        public string NamePath
        {
            get { return namepath; }
            set { namepath = value; }
        }
        [DataMember]
        public string ChannelId
        {
            get { return channelid; }
            set { channelid = value; }
        }
        [DataMember]
        public string Unit
        {
            get { return unit; }
            set { unit = value; }
        }
        [DataMember]
        public string LoggerId
        {
            get { return loggerId; }
            set { loggerId = value; }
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
        [DataMember]
        public double Lat
        {
            get { return lat; }
            set { lat = value; }
        }
        [DataMember]
        public double Log
        {
            get { return log; }
            set { log = value; }
        }
    }
}