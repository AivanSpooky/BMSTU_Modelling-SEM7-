using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using lab_04.Distributions;

namespace lab_04
{
    public static class SmoModels
    {
        public static int EventModel(IDistribution generator, IDistribution processor, int countTasks, int repeatProbability)
        {
            int tasksDone = 0;
            int curQueueLen = 0;
            int maxQueueLen = 0;
            bool free = true;
            bool processFlag = false;
            var events = new List<Event> { new Event(generator.Generate(), "g") };
            events.Sort();

            while (tasksDone < countTasks)
            {
                if (events.Count == 0) break; // Safety
                var eventItem = events[0];
                events.RemoveAt(0);

                if (eventItem.Type == "g")
                {
                    curQueueLen++;
                    if (curQueueLen > maxQueueLen) maxQueueLen = curQueueLen;
                    AddEvent(events, new Event(eventItem.Time + generator.Generate(), "g"));
                    if (free) processFlag = true;
                }
                else if (eventItem.Type == "p")
                {
                    tasksDone++;
                    if (_rnd.Next(1, 101) <= repeatProbability) curQueueLen++;
                    processFlag = true;
                }

                if (processFlag)
                {
                    if (curQueueLen > 0)
                    {
                        curQueueLen--;
                        AddEvent(events, new Event(eventItem.Time + processor.Generate(), "p"));
                        free = false;
                    }
                    else
                    {
                        free = true;
                    }
                    processFlag = false;
                }
            }
            return maxQueueLen;
        }

        private static readonly Random _rnd = new Random();

        private static void AddEvent(List<Event> events, Event newEvent)
        {
            int i = 0;
            while (i < events.Count && events[i].Time < newEvent.Time) i++;
            events.Insert(i, newEvent);
        }

        public static int StepModel(IDistribution generator, IDistribution processor, int countTasks, int repeatProbability, double step)
        {
            int tasksDone = 0;
            double timeCurrent = step;
            double timeGenerated = generator.Generate();
            double timeGeneratedPrev = 0;
            double timeProcessed = 0;

            int curQueueLen = 0;
            int maxQueueLen = 0;
            bool free = true;

            while (tasksDone < countTasks)
            {
                if (timeCurrent > timeGenerated)
                {
                    curQueueLen++;
                    if (curQueueLen > maxQueueLen) maxQueueLen = curQueueLen;
                    timeGeneratedPrev = timeGenerated;
                    timeGenerated += generator.Generate();
                }

                if (timeCurrent > timeProcessed)
                {
                    if (curQueueLen > 0)
                    {
                        bool wasFree = free;
                        if (free)
                        {
                            free = false;
                        }
                        else
                        {
                            tasksDone++;
                            curQueueLen--;
                            if (_rnd.Next(1, 101) <= repeatProbability) curQueueLen++;
                        }

                        if (wasFree)
                        {
                            timeProcessed = timeGeneratedPrev + processor.Generate();
                        }
                        else
                        {
                            timeProcessed += processor.Generate();
                        }
                    }
                    else
                    {
                        free = true;
                    }
                }

                timeCurrent += step;
            }
            return maxQueueLen;
        }
    }
}
