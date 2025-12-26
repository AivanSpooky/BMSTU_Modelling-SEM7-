using System;
namespace lab_03.Distributions
{
    public class UniformDistribution : IDistribution
    {
        public double A { get; }
        public double B { get; }

        public UniformDistribution(double a, double b)
        {
            A = a;
            B = b;
        }

        public string Validate() => A >= B ? "a должно быть меньше b" : "";

        public double PDF(double x) => (x >= A && x <= B) ? 1 / (B - A) : 0;

        public double CDF(double x)
        {
            if (x < A) return 0;
            if (x > B) return 1;
            return (x - A) / (B - A);
        }

        public double Mean => (A + B) / 2;

        public double Variance => Math.Pow(B - A, 2) / 12;

        public bool IsDiscrete => false;
    }
}
