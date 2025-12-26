using System;

namespace lab_03.Distributions
{
    public class ExponentialDistribution : IDistribution
    {
        public double Lambda { get; }

        public ExponentialDistribution(double lambda)
        {
            Lambda = lambda;
        }

        public string Validate() => Lambda <= 0 ? "λ должно быть > 0" : "";

        public double PDF(double x) => (x >= 0) ? Lambda * Math.Exp(-Lambda * x) : 0;

        public double CDF(double x) => (x >= 0) ? 1 - Math.Exp(-Lambda * x) : 0;

        public double Mean => 1 / Lambda;

        public double Variance => 1 / Math.Pow(Lambda, 2);

        public bool IsDiscrete => false;
    }
}
