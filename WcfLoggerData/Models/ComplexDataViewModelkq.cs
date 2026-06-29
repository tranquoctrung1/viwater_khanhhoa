using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class ComplexDataViewModelkq
    {
        DateTime timeStamp;
        double? output;
        double? minPressure;
        double? minFlowRate;
        double? maxFlowRate;
        double? maxPressure;
        double? mNF;
        [DataMember]
        public DateTime TimeStamp
        {
            get
            {
                return timeStamp;
            }

            set
            {
                timeStamp = value;
            }
        }
        [DataMember]
        public double? Output
        {
            get
            {
                return output;
            }

            set
            {
                output = value;
            }
        }
        [DataMember]
        public double? MinPressure
        {
            get
            {
                return minPressure;
            }

            set
            {
                minPressure = value;
            }
        }
        [DataMember]
        public double? MinFlowRate
        {
            get
            {
                return minFlowRate;
            }

            set
            {
                minFlowRate = value;
            }
        }
        [DataMember]
        public double? MaxFlowRate
        {
            get
            {
                return maxFlowRate;
            }

            set
            {
                maxFlowRate = value;
            }
        }
        [DataMember]
        public double? MaxPressure
        {
            get
            {
                return maxPressure;
            }

            set
            {
                maxPressure = value;
            }
        }
        [DataMember]
        public double? MNF
        {
            get
            {
                return mNF;
            }

            set
            {
                mNF = value;
            }
        }
    }
}