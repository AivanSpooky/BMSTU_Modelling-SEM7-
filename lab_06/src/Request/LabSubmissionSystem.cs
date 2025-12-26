using System;
using System.Collections.Generic;
using System.Linq;
using lab_06.Distributions;
namespace lab_06.Request
{
    public class LabSubmissionSystem
    {
        private readonly int studentAmount;
        private readonly int maxQueueSize;
        private readonly Random rnd = new Random();
        public LabSubmissionSystem(int studentAmount = 300, int maxQueueSize = 5)
        {
            this.studentAmount = studentAmount;
            this.maxQueueSize = maxQueueSize;
        }
        private static void AddEvent(List<Event> events, Event newEvent)
        {
            int i = 0;
            while (i < events.Count && events[i].Time < newEvent.Time) i++;
            events.Insert(i, newEvent);
        }
        public (double, double) SimulateEventBased(IDistribution generatorDist, List<IDistribution> teachersDist, double approveProb, IDistribution reworkDist)
        {
            int generated = 0;
            int lost = 0;
            int approved = 0;
            int reworks = 0;
            var teacherFinishTimes = new List<double> { -1, -1 };
            var events = new List<Event>();
            var queue = new Queue<int>();
            var reworkCounts = new Dictionary<int, int>();
            int nextStudentId = 0;
            int maxReworksPossible = 100;
            double nextArrivalTime = generatorDist.Generate();
            AddEvent(events, new Event(nextArrivalTime, EventType.Arrive, nextStudentId++));
            double currentTime = 0;
            var teacherMeans = teachersDist.Select(d => d.Mean).ToList();
            var sortedIndices = Enumerable.Range(0, 2).OrderBy(i => teacherMeans[i]).ToList();
            while (events.Count > 0)
            {
                var ev = events[0];
                events.RemoveAt(0);
                currentTime = ev.Time;
                if (ev.Type == EventType.Arrive || ev.Type == EventType.ReworkFinish)
                {
                    int freeIndex = -1;
                    foreach (var idx in sortedIndices)
                    {
                        if (teacherFinishTimes[idx] <= currentTime)
                        {
                            freeIndex = idx;
                            break;
                        }
                    }
                    if (freeIndex >= 0)
                    {
                        double serviceTime = teachersDist[freeIndex].Generate();
                        teacherFinishTimes[freeIndex] = currentTime + serviceTime;
                        AddEvent(events, new Event(teacherFinishTimes[freeIndex], EventType.TeacherFinish, ev.StudentId, freeIndex));
                    }
                    else
                    {
                        if (queue.Count < maxQueueSize)
                            queue.Enqueue(ev.StudentId);
                        else
                            lost++;
                    }
                    if (ev.Type == EventType.Arrive)
                    {
                        generated++;
                        if (generated < studentAmount)
                        {
                            double interTime = generatorDist.Generate();
                            nextArrivalTime = currentTime + interTime;
                            AddEvent(events, new Event(nextArrivalTime, EventType.Arrive, nextStudentId++));
                        }
                    }
                }
                else if (ev.Type == EventType.TeacherFinish)
                {
                    int index = ev.TeacherId.Value;
                    teacherFinishTimes[index] = -1;
                    if (rnd.NextDouble() < approveProb)
                        approved++;
                    else
                    {
                        reworks++;
                        if (!reworkCounts.TryGetValue(ev.StudentId, out int count))
                            count = 0;
                        count++;
                        reworkCounts[ev.StudentId] = count;
                        if (count > maxReworksPossible)
                            lost++;
                        else
                        {
                            double reworkTime = reworkDist.Generate();
                            AddEvent(events, new Event(currentTime + reworkTime, EventType.ReworkFinish, ev.StudentId));
                        }
                    }
                    if (queue.Count > 0)
                    {
                        int nextId = queue.Dequeue();
                        int freeIndexNext = -1;
                        foreach (var idx in sortedIndices)
                            if (teacherFinishTimes[idx] <= currentTime)
                            {
                                freeIndexNext = idx;
                                break;
                            }
                        double serviceTime = teachersDist[freeIndexNext].Generate();
                        teacherFinishTimes[freeIndexNext] = currentTime + serviceTime;
                        AddEvent(events, new Event(teacherFinishTimes[freeIndexNext], EventType.TeacherFinish, nextId, freeIndexNext));
                    }
                }
            }
            double rejectionProb = (double)lost / studentAmount;
            double avgReworks = approved > 0 ? (double)reworks / approved : 0;
            Console.WriteLine($"{lost}, {approved}, {reworks}");
            return (rejectionProb, avgReworks);
        }
    }
}