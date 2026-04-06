using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab_7
{
    public class MetricData
    {
        public string Name { get; set; }
        public double Value { get; set; }
        public double Threshold { get; set; }
    }

    public class MetricEventArgs
    {
        public string EventType { get; }
        public MetricData Data { get; }

        public MetricEventArgs(string eventType, MetricData data)
        {
            EventType = eventType;
            Data = data;
        }
    }
}
