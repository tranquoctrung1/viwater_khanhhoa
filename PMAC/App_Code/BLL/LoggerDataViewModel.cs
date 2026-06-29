using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PMAC.BLL
{
    /// <summary>
    /// Summary description for LoggerDataViewModel
    /// </summary>
    public class LoggerDataViewModel
    {
        public DateTime TimeStamp { get; set; }
        public double? FlowRate { get; set; }
        public double? ReverseFlow { get; set; }
        public double? Pressure { get; set; }
        public double? ForwardIndex { get; set; }
        public double? ReverseIndex { get; set; }
        public double? NetIndex { get; set; }
        
    }

    public class LoggerDataViewModel1
    {
        public DateTime TimeStamp { get; set; }
        public double? FlowRate { get; set; }
        public double? ForwardFlow { get; set; }
        public double? ReverseFlow { get; set; }
        public double? Pressure1 { get; set; }
        public double? Pressure2 { get; set; }
        public double? ForwardIndex { get; set; }
        public double? ReverseIndex { get; set; }
        public double? NetIndex { get; set; }
        public string SiteId { get; set; }
        public string SiteName { get; set; }
    }

    public class LoggerDataViewModel2
    {
        public DateTime TimeStamp { get; set; }
        public double? Value { get; set; }
        public string SiteAliasName { get; set; }
        public string ChannelDescription { get; set; }
        public string Unit { get; set; }
    }
}