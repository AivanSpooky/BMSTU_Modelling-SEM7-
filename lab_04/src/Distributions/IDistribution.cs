namespace lab_04.Distributions
{
    public interface IDistribution
    {
        double PDF(double x);
        double CDF(double x);
        double Mean { get; }
        double Variance { get; }
        bool IsDiscrete { get; }
        string Validate();
        double Generate();
    }
}
