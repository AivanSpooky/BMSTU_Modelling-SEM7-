using System.Collections.Generic;

namespace lab_03.Distributions
{
    public interface IDistribution
    {
        double PDF(double x);
        double CDF(double x);
        double Mean { get; }
        double Variance { get; }
        bool IsDiscrete { get; }
        string Validate();
    }
}
