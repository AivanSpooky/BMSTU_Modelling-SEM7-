using System;

namespace lab_05
{
    public class Event : IComparable<Event>
    {
        public double Time { get; }
        public string Type { get; } // "generate", "operator_finish", "processor_finish"
        public int? Id { get; } // index for operator or processor
        public Event(double time, string type, int? id = null)
        {
            Time = time;
            Type = type;
            Id = id;
        }
        public int CompareTo(Event other)
        {
            return Time.CompareTo(other.Time);
        }
    }
}
