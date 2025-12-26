using System;
namespace lab_06
{
    public enum EventType
    {
        Arrive,
        TeacherFinish,
        ReworkFinish
    }
    public class Event : IComparable<Event>
    {
        public double Time { get; }
        public EventType Type { get; }
        public int? TeacherId { get; }
        public int StudentId { get; }
        public Event(double time, EventType type, int studentId, int? teacherId = null)
        {
            Time = time;
            Type = type;
            StudentId = studentId;
            TeacherId = teacherId;
        }
        public int CompareTo(Event other)
        {
            return Time.CompareTo(other.Time);
        }
    }
}