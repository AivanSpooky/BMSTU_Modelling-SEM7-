using System;

namespace lab_04.Distributions
{
    public class NormalDistribution : BaseDistribution
    {
        public double Mu { get; }
        public double Sigma { get; }

        public NormalDistribution(double mu, double sigma)
        {
            Mu = mu;
            Sigma = sigma;
        }

        public override string Validate() => Sigma <= 0 ? "σ должно быть > 0" : "";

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

        public override double PDF(double x) => (1 / (Sigma * Math.Sqrt(2 * Math.PI))) * Math.Exp(-Math.Pow(x - Mu, 2) / (2 * Sigma * Sigma));

        public override double CDF(double x) => Phi((x - Mu) / Sigma);

        public override double Mean => Mu;

        public override double Variance => Sigma * Sigma;

        public override bool IsDiscrete => false;

        public override double Generate()
        {
            // Box-Muller transform
            double u1 = _rnd.NextDouble();
            double u2 = _rnd.NextDouble();
            double z = Math.Sqrt(-2 * Math.Log(u1)) * Math.Cos(2 * Math.PI * u2);
            return Mu + Sigma * z;
        }
    }
}
