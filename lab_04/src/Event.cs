using System;

namespace lab_04
{
    public class Event : IComparable<Event>
    {
        public double Time { get; }
        public string Type { get; } // "g" for generate, "p" for process

        public Event(double time, string type)
        {
            Time = time;
            Type = type;
        }

        public int CompareTo(Event other)
        {
            return Time.CompareTo(other.Time);
        }
    }
}
