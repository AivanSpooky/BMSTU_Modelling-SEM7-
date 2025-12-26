using System;
using MathNet.Numerics;

namespace lab_03.Distributions
{
    public class NormalDistribution : IDistribution
    {
        public double Mu { get; }
        public double Sigma { get; }

        public NormalDistribution(double mu, double sigma)
        {
            Mu = mu;
            Sigma = sigma;
        }

        public string Validate() => Sigma <= 0 ? "σ должно быть > 0" : "";

        private double Phi(double z)
        {
            if (z >= 0)
            {
                double t = 1.0 / (1.0 + 0.2316419 * z);
                double poly = t * (0.319381530 + t * (-0.356563782 + t * (1.781477937 + t * (-1.821255978 + t * 1.330274429))));
                return 1.0 - Math.Exp(-0.5 * z * z) * poly / Math.Sqrt(2 * Math.PI);
            }
            else
                return 1.0 - Phi(-z);
        }

        public double PDF(double x) => (1 / (Sigma * Math.Sqrt(2 * Math.PI))) * Math.Exp(-Math.Pow(x - Mu, 2) / (2 * Sigma * Sigma));

        public double CDF(double x) => Phi((x - Mu) / Sigma);
        //public double CDF(double x)
        //{
        //    double z = (x - Mu) / Sigma;
        //    return 0.5 * (1.0 + SpecialFunctions.Erf(z / Math.Sqrt(2.0)));
        //}

        public double Mean => Mu;

        public double Variance => Sigma * Sigma;

        public bool IsDiscrete => false;
    }
}
