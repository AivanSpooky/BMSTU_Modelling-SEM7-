using System;

namespace lab_04.Distributions
{
    public class ExponentialDistribution : BaseDistribution
    {
        public double Lambda { get; }

        public ExponentialDistribution(double lambda)
        {
            Lambda = lambda;
        }

        public override string Validate() => Lambda <= 0 ? "λ должно быть > 0" : "";

        public override double PDF(double x) => (x >= 0) ? Lambda * Math.Exp(-Lambda * x) : 0;

        public override double CDF(double x) => (x >= 0) ? 1 - Math.Exp(-Lambda * x) : 0;

        public override double Mean => 1 / Lambda;

        public override double Variance => 1 / Math.Pow(Lambda, 2);

        public override bool IsDiscrete => false;

        public override double Generate() => -Math.Log(_rnd.NextDouble()) / Lambda;
    }
}
