using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using lab_03.Distributions;

namespace lab_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void PlotDistribution(IDistribution dist, double x1, double x2)
        {
            chartCDF.Series["F"].Points.Clear();
            chartPDF.Series["f"].Points.Clear();

            if (dist.IsDiscrete)
            {
                chartPDF.Series["f"].ChartType = SeriesChartType.Column;
                chartPDF.Series["f"]["PointWidth"] = "0.8";
                chartCDF.Series["F"].ChartType = SeriesChartType.StepLine;
            }
            else
            {
                chartPDF.Series["f"].ChartType = SeriesChartType.Line;
                chartCDF.Series["F"].ChartType = SeriesChartType.Line;
            }

            const int points = 1000;

            if (!dist.IsDiscrete)
            {
                double step = (x2 - x1) / points;
                for (int i = 0; i <= points; i++)
                {
                    double x = x1 + i * step;
                    double cdfY = dist.CDF(x);
                    double pdfY = dist.PDF(x);
                    chartCDF.Series["F"].Points.AddXY(x, cdfY);
                    chartPDF.Series["f"].Points.AddXY(x, pdfY);
                }
            }
            else
            {
                int startK = (int)Math.Ceiling(x1);
                int endK = (int)Math.Floor(x2);
                if (startK < 0) startK = 0;

                for (int k = startK; k <= endK; k++)
                {
                    double cdfY = dist.CDF(k);
                    double pdfY = dist.PDF(k);
                    chartCDF.Series["F"].Points.AddXY(k, cdfY);
                    if (k < endK)
                        chartCDF.Series["F"].Points.AddXY(k + 0.0001, cdfY);
                    chartPDF.Series["f"].Points.AddXY(k, pdfY);
                }
            }

            chartCDF.ChartAreas[0].AxisX.Minimum = x1;
            chartCDF.ChartAreas[0].AxisX.Maximum = x2;
            chartPDF.ChartAreas[0].AxisX.Minimum = x1;
            chartPDF.ChartAreas[0].AxisX.Maximum = x2;
        }

        private void btnPlotUniform_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtUniformA.Text, out double a) || !double.TryParse(txtUniformB.Text, out double b) ||
                !double.TryParse(txtX1.Text, out double x1) || !double.TryParse(txtX2.Text, out double x2) || x1 >= x2)
            {
                MessageBox.Show("Неверные значения параметров или диапазона. x1 < x2.");
                return;
            }
            var dist = new UniformDistribution(a, b);
            string err = dist.Validate();
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err);
                return;
            }
            PlotDistribution(dist, x1, x2);
            lblMean.Text = $"Мат. ожидание: {dist.Mean:F2}";
            lblVariance.Text = $"Дисперсия: {dist.Variance:F2}";
        }

        private void btnPlotExponential_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtExpLambda.Text, out double lambda) ||
                !double.TryParse(txtX1.Text, out double x1) || !double.TryParse(txtX2.Text, out double x2) || x1 >= x2)
            {
                MessageBox.Show("Неверные значения параметров или диапазона. x1 < x2.");
                return;
            }
            if (x1 < 0) x1 = 0; // Non-negative
            var dist = new ExponentialDistribution(lambda);
            string err = dist.Validate();
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err);
                return;
            }
            PlotDistribution(dist, x1, x2);
            lblMean.Text = $"Мат. ожидание: {dist.Mean:F2}";
            lblVariance.Text = $"Дисперсия: {dist.Variance:F2}";
        }

        private void btnPlotNormal_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtNormalMu.Text, out double mu) || !double.TryParse(txtNormalSigma.Text, out double sigma) ||
                !double.TryParse(txtX1.Text, out double x1) || !double.TryParse(txtX2.Text, out double x2) || x1 >= x2)
            {
                MessageBox.Show("Неверные значения параметров или диапазона. x1 < x2.");
                return;
            }
            var dist = new NormalDistribution(mu, sigma);
            string err = dist.Validate();
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err);
                return;
            }
            PlotDistribution(dist, x1, x2);
            lblMean.Text = $"Мат. ожидание: {dist.Mean:F2}";
            lblVariance.Text = $"Дисперсия: {dist.Variance:F2}";
        }

        private void btnPlotErlang_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtErlangK.Text, out int k) || !double.TryParse(txtErlangLambda.Text, out double lambda) ||
                !double.TryParse(txtX1.Text, out double x1) || !double.TryParse(txtX2.Text, out double x2) || x1 >= x2)
            {
                MessageBox.Show("Неверные значения параметров или диапазона. k целое, x1 < x2.");
                return;
            }
            if (x1 < 0) x1 = 0; // Non-negative
            var dist = new ErlangDistribution(k, lambda);
            string err = dist.Validate();
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err);
                return;
            }
            PlotDistribution(dist, x1, x2);
            lblMean.Text = $"Мат. ожидание: {dist.Mean:F2}";
            lblVariance.Text = $"Дисперсия: {dist.Variance:F2}";
        }

        private void btnPlotPoisson_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtPoissonLambda.Text, out double lambda) ||
                !double.TryParse(txtX1.Text, out double x1) || !double.TryParse(txtX2.Text, out double x2) || x1 >= x2)
            {
                MessageBox.Show("Неверные значения параметров или диапазона. x1 < x2.");
                return;
            }
            if (x1 < 0) x1 = 0;
            var dist = new PoissonDistribution(lambda);
            string err = dist.Validate();
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err);
                return;
            }
            PlotDistribution(dist, x1, x2);
            lblMean.Text = $"Мат. ожидание: {dist.Mean:F2}";
            lblVariance.Text = $"Дисперсия: {dist.Variance:F2}";
        }
    }
}