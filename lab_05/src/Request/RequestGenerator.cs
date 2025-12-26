using lab_05.Distributions;

namespace lab_05.Request
{
    public class RequestGenerator
    {
        private double remainingTime = 0;
        private double generatedTime = 0;
        private readonly IDistribution distribution;

        public RequestGenerator(IDistribution distribution)
        {
            this.distribution = distribution;
        }

        public bool CanGenerate() => remainingTime <= 0; // Adjusted for <=0 as in Python effective behavior

        public bool CanNotGenerate() => !CanGenerate();

        public bool IsNewRequest() => remainingTime == generatedTime;

        public bool IsNotNewRequest() => !IsNewRequest();

        public void UpdateGeneratingTime(double deltaT = 0.01)
        {
            remainingTime -= deltaT;
            if (CanGenerate())
            {
                generatedTime = distribution.Generate();
                remainingTime = generatedTime;
            }
        }
    }
}
