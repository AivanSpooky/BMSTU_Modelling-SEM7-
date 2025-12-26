using System;
using System.Collections.Generic;
using lab_05.Distributions;

namespace lab_05.Request
{
    public class InfoSystem
    {
        private readonly int requestAmount;
        private readonly double deltaT;

        public InfoSystem(int requestAmount = 300, double deltaT = 0.01)
        {
            this.requestAmount = requestAmount;
            this.deltaT = deltaT;
        }

        private static RequestOperator FindFreeOperator(List<RequestOperator> operators)
        {
            foreach (var operatorObj in operators)
            {
                if (operatorObj.IsNotBusy())
                    return operatorObj;
            }
            return null;
        }

        public double Simulate(IDistribution generatorDist, List<IDistribution> operatorsDist, List<double> processingTimes)
        {
            var generator = new RequestGenerator(generatorDist);
            var queues = new List<RequestQueue>();
            for (int i = 0; i < processingTimes.Count; i++)
                queues.Add(new RequestQueue());

            var operators = new List<RequestOperator>();
            foreach (var opDist in operatorsDist)
                operators.Add(new RequestOperator(opDist));

            var computers = new List<RequestProcessor>();
            foreach (var procTime in processingTimes)
                computers.Add(new RequestProcessor(procTime));

            double modelingTime = 0;
            int rejected = 0, processed = 0;
            int a = 0;

            while (processed + rejected < requestAmount)
            {
                modelingTime += deltaT;

                generator.UpdateGeneratingTime(deltaT);
                if (generator.IsNewRequest() && a < requestAmount)
                {
                    a++;
                    var freeOperator = FindFreeOperator(operators);
                    if (freeOperator != null)
                    {
                        freeOperator.StartOperatingRequest();
                    }
                    else
                    {
                        rejected++;
                    }
                }

                for (int index = 0; index < operators.Count; index++)
                {
                    var queue = (index < 2) ? queues[0] : queues[1];
                    operators[index].UpdateOperatingTime(queue, deltaT);
                }

                for (int index = 0; index < computers.Count; index++)
                {
                    computers[index].UpdateProcessingTime(queues[index], deltaT);
                    if (computers[index].IsNewRequest())
                    {
                        processed++;
                    }
                }
            }

            return (double)rejected / (processed + rejected);
        }

        private static void AddEvent(List<Event> events, Event newEvent)
        {
            int i = 0;
            while (i < events.Count && events[i].Time < newEvent.Time) i++;
            events.Insert(i, newEvent);
        }

        public double SimulateEventBased(IDistribution generatorDist, List<IDistribution> operatorsDist, List<double> processingTimes)
        {
            int rejected = 0, processed = 0;
            var queues = new List<RequestQueue> { new RequestQueue(), new RequestQueue() };
            var operatorFinishTimes = new List<double> { -1, -1, -1 };
            var processorFinishTimes = new List<double> { -1, -1 };
            var events = new List<Event>();
            double nextGenTime = generatorDist.Generate();
            AddEvent(events, new Event(nextGenTime, "generate"));
            double currentTime = 0;
            int a = 0;

            while (processed + rejected < requestAmount && events.Count > 0)
            {
                var ev = events[0];
                events.RemoveAt(0);
                currentTime = ev.Time;

                if (ev.Type == "generate")
                {
                    if (a >= requestAmount)
                        continue;
                    a++;
                    int freeIndex = -1;
                    for (int i = 0; i < 3; i++)
                    {
                        if (operatorFinishTimes[i] < currentTime)
                        {
                            freeIndex = i;
                            break;
                        }
                    }
                    if (freeIndex >= 0)
                    {
                        double opTime = operatorsDist[freeIndex].Generate();
                        operatorFinishTimes[freeIndex] = currentTime + opTime;
                        AddEvent(events, new Event(operatorFinishTimes[freeIndex], "operator_finish", freeIndex));
                    }
                    else
                    {
                        rejected++;
                    }
                    nextGenTime = currentTime + generatorDist.Generate();
                    AddEvent(events, new Event(nextGenTime, "generate"));
                }
                else if (ev.Type == "operator_finish")
                {
                    int index = ev.Id.Value;
                    operatorFinishTimes[index] = -1;
                    int queueIndex = index < 2 ? 0 : 1;
                    queues[queueIndex].AddRequest();
                    if (processorFinishTimes[queueIndex] < currentTime)
                    {
                        queues[queueIndex].RemoveRequest();
                        double procTime = processingTimes[queueIndex];
                        processorFinishTimes[queueIndex] = currentTime + procTime;
                        AddEvent(events, new Event(processorFinishTimes[queueIndex], "processor_finish", queueIndex));
                    }
                }
                else if (ev.Type == "processor_finish")
                {
                    int index = ev.Id.Value;
                    processed++;
                    processorFinishTimes[index] = -1;
                    if (queues[index].IsNotEmpty())
                    {
                        queues[index].RemoveRequest();
                        double procTime = processingTimes[index];
                        processorFinishTimes[index] = currentTime + procTime;
                        AddEvent(events, new Event(processorFinishTimes[index], "processor_finish", index));
                    }
                }
            }
            Console.WriteLine($"{rejected}, {(processed)}");
            return (double)rejected / (processed + rejected);
        }
    }
}
