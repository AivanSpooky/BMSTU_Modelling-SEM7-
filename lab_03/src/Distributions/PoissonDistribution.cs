using System;

namespace lab_03.Distributions
{
    public class PoissonDistribution : IDistribution
    {
        public double Lambda { get; }

        public PoissonDistribution(double lambda)
        {
            Lambda = lambda;
        }

        public string Validate() => Lambda <= 0 ? "λ должно быть > 0" : "";

        private static double Factorial(int n)
        {
            if (n == 0 || n == 1) return 1;
            double fact = 1;
            for (int i = 2; i <= n; i++) fact *= i;
            return fact;
        }

        private double PMF(int k) => (k < 0) ? 0 : Math.Exp(-Lambda) * Math.Pow(Lambda, k) / Factorial(k);

        public double PDF(double x)
        {
            int k = (int)Math.Floor(x);
            return PMF(k);
        }

        public double CDF(double x)
        {
            if (x < 0) return 0;
            int maxK = (int)Math.Floor(x);
            double sum = 0;
            for (int k = 0; k <= maxK; k++)
                sum += PMF(k);
            return sum;
        }

        public double Mean => Lambda;

        public double Variance => Lambda;

        public bool IsDiscrete => true;
    }
}
