namespace lab_05.Request
{
    public class RequestProcessor
    {
        private double remainingTime = 0;
        private readonly double processingTime;

        public RequestProcessor(double processingTime)
        {
            this.processingTime = processingTime;
        }

        public bool IsBusy() => remainingTime > 0;

        public bool IsNotBusy() => !IsBusy();

        public bool IsNewRequest() => remainingTime == processingTime;

        public bool IsNotNewRequest() => !IsNewRequest();

        public void UpdateProcessingTime(RequestQueue queue, double deltaT = 0.01)
        {
            remainingTime -= deltaT;
            if (IsNotBusy() && queue.IsNotEmpty())
            {
                queue.RemoveRequest();
                remainingTime = processingTime;
            }
        }
    }
}
