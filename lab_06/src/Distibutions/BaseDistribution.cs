using System;

namespace lab_06.Distributions
{
    public abstract class BaseDistribution : IDistribution
    {
        protected readonly Random _rnd = new Random();

        public abstract double PDF(double x);
        public abstract double CDF(double x);
        public abstract double Mean { get; }
        public abstract double Variance { get; }
        public abstract bool IsDiscrete { get; }
        public abstract string Validate();
        public abstract double Generate();
    }
}
