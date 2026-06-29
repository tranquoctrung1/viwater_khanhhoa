using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfLoggerData.Models
{
    [DataContract]
    public class ComplexDataViewModel
    {
        DateTime timeStamp;
        double? forwardFlow;
        double? reverseFlow;
        double? minForwardFlow;
        double? minreverseFlow;
        double? maxforwardFlow;
        double? maxreverseFlow;
        double? minpressure1;
        double? minpressure2;

        [DataMember]
        public double? ForwardFlow
        {
            get
            {
                return forwardFlow;
            }

            set
            {
                forwardFlow = value;
            }
        }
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
        public double? ReverseFlow
        {
            get
            {
                return reverseFlow;
            }

            set
            {
                reverseFlow = value;
            }
        }
        [DataMember]
        public double? MinForwardFlow
        {
            get
            {
                return minForwardFlow;
            }

            set
            {
                minForwardFlow = value;
            }
        }
        [DataMember]
        public double? MinreverseFlow
        {
            get
            {
                return minreverseFlow;
            }

            set
            {
                minreverseFlow = value;
            }
        }
        [DataMember]
        public double? MaxforwardFlow
        {
            get
            {
                return maxforwardFlow;
            }

            set
            {
                maxforwardFlow = value;
            }
        }
        [DataMember]
        public double? MaxreverseFlow
        {
            get
            {
                return maxreverseFlow;
            }

            set
            {
                maxreverseFlow = value;
            }
        }
        [DataMember]
        public double? Minpressure1
        {
            get
            {
                return minpressure1;
            }

            set
            {
                minpressure1 = value;
            }
        }
        [DataMember]
        public double? Minpressure2
        {
            get
            {
                return minpressure2;
            }

            set
            {
                minpressure2 = value;
            }
        }
    }
}