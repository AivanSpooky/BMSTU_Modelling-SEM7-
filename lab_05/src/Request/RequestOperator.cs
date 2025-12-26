using lab_05.Distributions;

namespace lab_05.Request
{
    public class RequestOperator
    {
        private double remainingTime = 0;
        private bool haveRequest = false;
        private readonly IDistribution distribution;

        public RequestOperator(IDistribution distribution)
        {
            this.distribution = distribution;
        }

        public bool IsBusy() => remainingTime > 0;

        public bool IsNotBusy() => !IsBusy();

        public void UpdateOperatingTime(RequestQueue queue, double deltaT = 0.01)
        {
            remainingTime -= deltaT;
            if (IsNotBusy() && haveRequest)
            {
                queue.AddRequest();
                haveRequest = false;
            }
        }

        public void StartOperatingRequest()
        {
            haveRequest = true;
            remainingTime = distribution.Generate();
        }
    }
}
