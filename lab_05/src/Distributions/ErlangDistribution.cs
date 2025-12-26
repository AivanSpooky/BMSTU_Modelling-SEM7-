using System;

namespace lab_05.Distributions
{
    public class ErlangDistribution : BaseDistribution
    {
        public int K { get; }
        public double Lambda { get; }

        public ErlangDistribution(int k, double lambda)
        {
            K = k;
            Lambda = lambda;
        }

        public override string Validate() => (K < 1 || Lambda <= 0) ? "k > 0 (целое), λ > 0" : "";

        private static double Factorial(int n)
        {
            if (n == 0 || n == 1) return 1;
            double fact = 1;
            for (int i = 2; i <= n; i++) fact *= i;
            return fact;
        }

        public override double PDF(double x) => (x >= 0) ? Math.Pow(Lambda, K) * Math.Pow(x, K - 1) * Math.Exp(-Lambda * x) / Factorial(K - 1) : 0;

        public override double CDF(double x)
        {
            if (x < 0) return 0;
            double sum = 0;
            for (int i = 0; i < K; i++)
                sum += Math.Pow(Lambda * x, i) / Factorial(i);
            return 1 - Math.Exp(-Lambda * x) * sum;
        }

        public override double Mean => K / Lambda;

        public override double Variance => K / Math.Pow(Lambda, 2);

        public override bool IsDiscrete => false;

        public override double Generate()
        {
            double sum = 0;
            for (int i = 0; i < K; i++)
            {
                sum += -Math.Log(_rnd.NextDouble()) / Lambda;
            }
            return sum;
        }
    }
}
