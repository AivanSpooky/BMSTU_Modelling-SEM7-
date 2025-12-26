using System;

namespace lab_06.Distributions
{
    public class UniformDistribution : BaseDistribution
    {
        public double A { get; }
        public double B { get; }

        public UniformDistribution(double a, double b)
        {
            A = a;
            B = b;
        }

        public override string Validate() => A >= B ? "a должно быть меньше b" : "";

        public override double PDF(double x) => (x >= A && x <= B) ? 1 / (B - A) : 0;

        public override double CDF(double x)
        {
            if (x < A) return 0;
            if (x > B) return 1;
            return (x - A) / (B - A);
        }

        public override double Mean => (A + B) / 2;

        public override double Variance => Math.Pow(B - A, 2) / 12;

        public override bool IsDiscrete => false;

        public override double Generate() => A + (B - A) * _rnd.NextDouble();
    }
}
