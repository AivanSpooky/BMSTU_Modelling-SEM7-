using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using lab_04.Distributions;

namespace lab_04
{
    public partial class MainForm : Form
    {
        // Generator controls
        private Label lblGenerator;
        private ComboBox cmbGeneratorDist;
        private Label lblGenParam1;
        private TextBox txtGenParam1;
        private Label lblGenParam2;
        private TextBox txtGenParam2;

        // Processor controls
        private Label lblProcessor;
        private ComboBox cmbProcessorDist;
        private Label lblProcParam1;
        private TextBox txtProcParam1;
        private Label lblProcParam2;
        private TextBox txtProcParam2;

        // Parameters
        private Label lblParameters;
        private Label lblCountTasks;
        private TextBox txtCountTasks;
        private Label lblRepeatProbability;
        private TextBox txtRepeatProbability;
        private Label lblStep;
        private TextBox txtStep;

        // Results
        private Label lblResults;
        private Label lblMaxQueue;
        private Label lblStepApproach;
        private TextBox txtStepApproach;
        private Label lblEventApproach;
        private TextBox txtEventApproach;

        // Buttons
        private Button btnSolve;
        private Button btnAbout;

        // Layout
        private TableLayoutPanel tableLayout;
        private Panel pnlGenerator, pnlProcessor, pnlParameters, pnlResults, pnlButtons;

        public MainForm()
        {
            InitializeComponents();
            LoadDefaultValues();
        }

        private void InitializeComponents()
        {
            this.Size = new Size(800, 600);
            this.Text = "Лабораторная работа №4";
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.AliceBlue; // Blue theme

            tableLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 2 };
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F)); // Top row
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F)); // Bottom row
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F)); // Buttons row
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.Controls.Add(tableLayout);

            // Panels for sections
            pnlGenerator = new Panel { Dock = DockStyle.Fill, BackColor = Color.LightBlue };
            tableLayout.Controls.Add(pnlGenerator, 0, 0);

            pnlProcessor = new Panel { Dock = DockStyle.Fill, BackColor = Color.LightBlue };
            tableLayout.Controls.Add(pnlProcessor, 1, 0);

            pnlParameters = new Panel { Dock = DockStyle.Fill, BackColor = Color.LightCyan };
            tableLayout.Controls.Add(pnlParameters, 0, 1);

            pnlResults = new Panel { Dock = DockStyle.Fill, BackColor = Color.LightCyan };
            tableLayout.Controls.Add(pnlResults, 1, 1);

            pnlButtons = new Panel { Dock = DockStyle.Fill };
            tableLayout.Controls.Add(pnlButtons, 0, 2);
            tableLayout.SetColumnSpan(pnlButtons, 2);

            // Generator Section controls (define before adding)
            lblGenerator = new Label { Text = "ГЕНЕРАТОР", Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.CornflowerBlue, ForeColor = Color.White, Dock = DockStyle.Top, Height = 30 };
            var lblGenDist = new Label { Text = "Закон распределения", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            cmbGeneratorDist = new ComboBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGeneratorDist.Items.AddRange(new string[] { "Равномерное", "Эрланга", "Экспоненциальное", "Нормальное", "Пуассона" });
            cmbGeneratorDist.SelectedIndexChanged += CmbGeneratorDist_SelectedIndexChanged;
            lblGenParam1 = new Label { Text = "a", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            txtGenParam1 = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25 };
            lblGenParam2 = new Label { Text = "b", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20, Visible = true };
            txtGenParam2 = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25, Visible = true };

            // Add in reverse order for top-to-bottom stacking
            pnlGenerator.Controls.Add(txtGenParam2);
            pnlGenerator.Controls.Add(lblGenParam2);
            pnlGenerator.Controls.Add(txtGenParam1);
            pnlGenerator.Controls.Add(lblGenParam1);
            pnlGenerator.Controls.Add(cmbGeneratorDist);
            pnlGenerator.Controls.Add(lblGenDist);
            pnlGenerator.Controls.Add(lblGenerator);

            // Processor Section controls (similar)
            lblProcessor = new Label { Text = "ОБСЛУЖИВАЮЩИЙ АППАРАТ", Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.CornflowerBlue, ForeColor = Color.White, Dock = DockStyle.Top, Height = 30 };
            var lblProcDist = new Label { Text = "Закон распределения", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            cmbProcessorDist = new ComboBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbProcessorDist.Items.AddRange(new string[] { "Равномерное", "Эрланга", "Экспоненциальное", "Нормальное", "Пуассона" });
            cmbProcessorDist.SelectedIndexChanged += CmbProcessorDist_SelectedIndexChanged;
            lblProcParam1 = new Label { Text = "k", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            txtProcParam1 = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25 };
            lblProcParam2 = new Label { Text = "λ", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20, Visible = true };
            txtProcParam2 = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25, Visible = true };

            // Add in reverse order
            pnlProcessor.Controls.Add(txtProcParam2);
            pnlProcessor.Controls.Add(lblProcParam2);
            pnlProcessor.Controls.Add(txtProcParam1);
            pnlProcessor.Controls.Add(lblProcParam1);
            pnlProcessor.Controls.Add(cmbProcessorDist);
            pnlProcessor.Controls.Add(lblProcDist);
            pnlProcessor.Controls.Add(lblProcessor);

            // Parameters Section controls
            lblParameters = new Label { Text = "ПАРАМЕТРЫ", Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.CornflowerBlue, ForeColor = Color.White, Dock = DockStyle.Top, Height = 30 };
            lblCountTasks = new Label { Text = "Количество заявок", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            txtCountTasks = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25 };
            lblRepeatProbability = new Label { Text = "Вероятность возврата заявки", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            txtRepeatProbability = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25 };
            lblStep = new Label { Text = "Временной шаг", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            txtStep = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25 };

            // Add in reverse order
            pnlParameters.Controls.Add(txtStep);
            pnlParameters.Controls.Add(lblStep);
            pnlParameters.Controls.Add(txtRepeatProbability);
            pnlParameters.Controls.Add(lblRepeatProbability);
            pnlParameters.Controls.Add(txtCountTasks);
            pnlParameters.Controls.Add(lblCountTasks);
            pnlParameters.Controls.Add(lblParameters);

            // Results Section controls
            lblResults = new Label { Text = "РЕЗУЛЬТАТ", Font = new Font("Arial", 14, FontStyle.Bold), BackColor = Color.CornflowerBlue, ForeColor = Color.White, Dock = DockStyle.Top, Height = 30 };
            lblMaxQueue = new Label { Text = "Максимальная длина очереди", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            lblStepApproach = new Label { Text = "Пошаговый подход", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            txtStepApproach = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25, ReadOnly = true };
            lblEventApproach = new Label { Text = "Событийный подход", Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 20 };
            txtEventApproach = new TextBox { Font = new Font("Arial", 12), Dock = DockStyle.Top, Height = 25, ReadOnly = true };

            // Add in reverse order
            pnlResults.Controls.Add(txtEventApproach);
            pnlResults.Controls.Add(lblEventApproach);
            pnlResults.Controls.Add(txtStepApproach);
            pnlResults.Controls.Add(lblStepApproach);
            pnlResults.Controls.Add(lblMaxQueue);
            pnlResults.Controls.Add(lblResults);

            // Buttons
            btnSolve = new Button { Text = "Решить", Font = new Font("Arial", 12), BackColor = Color.DodgerBlue, ForeColor = Color.White, Size = new Size(350, 30), Location = new Point(10, 10) };
            btnSolve.Click += BtnSolve_Click;
            pnlButtons.Controls.Add(btnSolve);

            btnAbout = new Button { Text = "Информация о программе", Font = new Font("Arial", 12), BackColor = Color.DodgerBlue, ForeColor = Color.White, Size = new Size(350, 30), Location = new Point(370, 10) };
            btnAbout.Click += BtnAbout_Click;
            pnlButtons.Controls.Add(btnAbout);
        }

        private void CmbGeneratorDist_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateParamLabels(cmbGeneratorDist.SelectedItem.ToString(), lblGenParam1, lblGenParam2, txtGenParam1, txtGenParam2);
        }

        private void CmbProcessorDist_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateParamLabels(cmbProcessorDist.SelectedItem.ToString(), lblProcParam1, lblProcParam2, txtProcParam1, txtProcParam2);
        }

        private void UpdateParamLabels(string distName, Label param1, Label param2, TextBox txt1, TextBox txt2)
        {
            switch (distName)
            {
                case "Равномерное":
                    param1.Text = "a";
                    param2.Text = "b";
                    param2.Visible = true;
                    txt2.Visible = true;
                    break;
                case "Эрланга":
                    param1.Text = "k";
                    param2.Text = "λ";
                    param2.Visible = true;
                    txt2.Visible = true;
                    break;
                case "Экспоненциальное":
                    param1.Text = "λ";
                    param2.Visible = false;
                    txt2.Visible = false;
                    break;
                case "Нормальное":
                    param1.Text = "μ";
                    param2.Text = "σ";
                    param2.Visible = true;
                    txt2.Visible = true;
                    break;
                case "Пуассона":
                    param1.Text = "λ";
                    param2.Visible = false;
                    txt2.Visible = false;
                    break;
            }
        }

        private void LoadDefaultValues()
        {
            cmbGeneratorDist.SelectedIndex = 0; // Uniform
            txtGenParam1.Text = "-5";
            txtGenParam2.Text = "5";

            cmbProcessorDist.SelectedIndex = 1; // Erlang
            txtProcParam1.Text = "3";
            txtProcParam2.Text = "2";

            txtCountTasks.Text = "100";
            txtRepeatProbability.Text = "0";
            txtStep.Text = "0,01";
        }

        private void BtnAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Промоделировать систему, состоящую из генератора, памяти и обслуживающего аппарата. Генератор подает сообщения, распределенные по равномерному закону, они приходят в память и выбираются на обработку по закону из ЛР1 (Эрланга). Количество заявок конечно и задано. Предусмотреть случай, когда обработанная заявка возвращается обратно в очередь. Определить оптимальную длину очереди, при которой не будет потерянных сообщений. Реализовать двумя способами: используя пошаговый и событийный подходы.", "О программе");
        }

        private void BtnSolve_Click(object sender, EventArgs e)
        {
            IDistribution generator = CreateDistribution(cmbGeneratorDist.SelectedItem.ToString(), txtGenParam1, txtGenParam2);
            if (generator == null) return;

            IDistribution processor = CreateDistribution(cmbProcessorDist.SelectedItem.ToString(), txtProcParam1, txtProcParam2);
            if (processor == null) return;

            if (!int.TryParse(txtCountTasks.Text, out int countTasks) || countTasks <= 0)
            {
                MessageBox.Show("Неверно задано количество заявок!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtRepeatProbability.Text, out int repeatProbability) || repeatProbability < 0 || repeatProbability > 100)
            {
                MessageBox.Show("Неверно задана вероятность возврата заявки!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtStep.Text, out double step) || step <= 0)
            {
                MessageBox.Show("Неверно задан временной шаг!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int eventMax = SmoModels.EventModel(generator, processor, countTasks, repeatProbability);
            int stepMax = SmoModels.StepModel(generator, processor, countTasks, repeatProbability, step);

            txtEventApproach.Text = eventMax.ToString();
            txtStepApproach.Text = stepMax.ToString();
        }

        private IDistribution CreateDistribution(string distName, TextBox param1, TextBox param2)
        {
            try
            {
                switch (distName)
                {
                    case "Равномерное":
                        double a = double.Parse(param1.Text);
                        double b = double.Parse(param2.Text);
                        var uniform = new UniformDistribution(a, b);
                        string valU = uniform.Validate();
                        if (!string.IsNullOrEmpty(valU))
                        {
                            MessageBox.Show(valU, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return null;
                        }
                        return uniform;
                    case "Эрланга":
                        int k = int.Parse(param1.Text);
                        double lambdaE = double.Parse(param2.Text);
                        var erlang = new ErlangDistribution(k, lambdaE);
                        string valE = erlang.Validate();
                        if (!string.IsNullOrEmpty(valE))
                        {
                            MessageBox.Show(valE, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return null;
                        }
                        return erlang;
                    case "Экспоненциальное":
                        double lambdaExp = double.Parse(param1.Text);
                        var exp = new ExponentialDistribution(lambdaExp);
                        string valExp = exp.Validate();
                        if (!string.IsNullOrEmpty(valExp))
                        {
                            MessageBox.Show(valExp, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return null;
                        }
                        return exp;
                    case "Нормальное":
                        double mu = double.Parse(param1.Text);
                        double sigma = double.Parse(param2.Text);
                        var normal = new NormalDistribution(mu, sigma);
                        string valN = normal.Validate();
                        if (!string.IsNullOrEmpty(valN))
                        {
                            MessageBox.Show(valN, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return null;
                        }
                        return normal;
                    case "Пуассона":
                        double lambdaP = double.Parse(param1.Text);
                        var poisson = new PoissonDistribution(lambdaP);
                        string valP = poisson.Validate();
                        if (!string.IsNullOrEmpty(valP))
                        {
                            MessageBox.Show(valP, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return null;
                        }
                        return poisson;
                    default:
                        return null;
                }
            }
            catch
            {
                MessageBox.Show("Неверно заданы параметры распределения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
        }
    }
}
