using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using lab_06.Distributions;
using lab_06.Request;
namespace lab_06
{
    public partial class MainForm : Form
    {
        private Label resultLabel;
        private int studentAmount = 300;
        private double generatorLambda = 0.1;
        private double teacher1LowerBound = 8;
        private double teacher1UpperBound = 12;
        private double teacher2LowerBound = 12;
        private double teacher2UpperBound = 18;
        private double approveProbability = 0.8;
        private double reworkLambda = 0.05;
        private int maxQueueSize = 5;
        public MainForm()
        {
            InitializeComponent();
            this.Text = "Лабораторная работа №6. Моделирование процесса сдачи лабораторных работ";
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.Font = new Font("Verdana", 10);
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoSize = true
            };
            this.Controls.Add(mainPanel);
            int row = 0;
            var modeHeader = new Label
            {
                Text = "Режим симуляции: Событийный",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(modeHeader, 0, row++);
            var mainGroup = CreateMainGroup();
            mainPanel.Controls.Add(mainGroup, 0, row++);
            var generatorHeader = new Label
            {
                Text = "Cтуденты (Экспоненциальное)",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(generatorHeader, 0, row++);
            var generatorGroup = CreateExponentialGroup(
                "Параметры генератора",
                generatorLambda,
                v => generatorLambda = v);
            mainPanel.Controls.Add(generatorGroup, 0, row++);
            var teachersHeader = new Label
            {
                Text = "Проверяющие (Равномерное)",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(teachersHeader, 0, row++);
            var teachersPanel = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                AutoSize = true
            };
            var teacher1Group = CreateDistributionGroup(
                "Параметры проверяющего 1",
                teacher1LowerBound,
                teacher1UpperBound,
                v => teacher1LowerBound = v,
                v => teacher1UpperBound = v);
            teachersPanel.Controls.Add(teacher1Group, 0, 0);
            var teacher2Group = CreateDistributionGroup(
                "Параметры проверяющего 2",
                teacher2LowerBound,
                teacher2UpperBound,
                v => teacher2LowerBound = v,
                v => teacher2UpperBound = v);
            teachersPanel.Controls.Add(teacher2Group, 1, 0);
            mainPanel.Controls.Add(teachersPanel, 0, row++);
            var feedbackHeader = new Label
            {
                Text = "Параметры обратной связи",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(feedbackHeader, 0, row++);
            var feedbackPanel = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                AutoSize = true
            };
            var approveGroup = CreateProbabilityGroup(
                "Вероятность утверждения",
                approveProbability,
                v => approveProbability = v);
            feedbackPanel.Controls.Add(approveGroup, 0, 0);
            var reworkGroup = CreateExponentialGroup(
                "Параметры доработки",
                reworkLambda,
                v => reworkLambda = v);
            feedbackPanel.Controls.Add(reworkGroup, 1, 0);
            mainPanel.Controls.Add(feedbackPanel, 0, row++);
            var queueHeader = new Label
            {
                Text = "Параметры очереди",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(queueHeader, 0, row++);
            var queueGroup = CreateQueueGroup(
                "Макс. длина очереди (0 = без очереди)",
                maxQueueSize,
                v => maxQueueSize = v);
            mainPanel.Controls.Add(queueGroup, 0, row++);
            var simulateButton = new Button { Text = "Смоделировать", AutoSize = true };
            simulateButton.Click += Simulate_Click;
            mainPanel.Controls.Add(simulateButton, 0, row++);
            var resultHeader = new Panel
            {
                BackColor = Color.CornflowerBlue,
                AutoSize = true
            };
            var resultHeaderLabel = new Label
            {
                Text = "РЕЗУЛЬТАТ",
                ForeColor = Color.White,
                Font = new Font("Verdana", 12, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true
            };
            resultHeader.Controls.Add(resultHeaderLabel);
            mainPanel.Controls.Add(resultHeader, 0, row++);
            resultLabel = new Label { Text = "", AutoSize = true, ForeColor = System.Drawing.Color.Black };
            mainPanel.Controls.Add(resultLabel, 0, row++);
        }
        private GroupBox CreateMainGroup()
        {
            var group = new GroupBox { Text = "Основные параметры", BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold);
            var mainTable = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, AutoSize = true };
            mainTable.Controls.Add(new Label { Text = "Количество студентов:", Font = this.Font }, 0, 0);
            var studentAmountNumeric = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = studentAmount };
            studentAmountNumeric.ValueChanged += (s, e) => studentAmount = (int)studentAmountNumeric.Value;
            mainTable.Controls.Add(studentAmountNumeric, 1, 0);
            group.Controls.Add(mainTable);
            return group;
        }
        private GroupBox CreateExponentialGroup(string title, double initialLambda, Action<double> setLambda)
        {
            var group = new GroupBox { Text = title, BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold);
            var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, AutoSize = true };
            table.Controls.Add(new Label { Text = "Lambda (λ):", Font = this.Font }, 0, 0);
            var lambdaNumeric = new NumericUpDown { DecimalPlaces = 4, Increment = 0.01M, Minimum = 0.0001M, Maximum = 1000, Value = (decimal)initialLambda };
            lambdaNumeric.ValueChanged += (s, e) => setLambda((double)lambdaNumeric.Value);
            table.Controls.Add(lambdaNumeric, 1, 0);
            group.Controls.Add(table);
            return group;
        }
        private GroupBox CreateDistributionGroup(string title, double initialLower, double initialUpper, Action<double> setLower, Action<double> setUpper)
        {
            var group = new GroupBox { Text = title, BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold);
            var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 3, AutoSize = true };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            table.Controls.Add(new Label { Text = "Равномерное распределение", Font = this.Font }, 0, 0);
            table.Controls.Add(new Label { Text = "Нижняя граница:", Font = this.Font }, 0, 1);
            var lowerNumeric = new NumericUpDown { DecimalPlaces = 2, Increment = 1, Minimum = 0, Maximum = 1000, Value = (decimal)initialLower };
            lowerNumeric.ValueChanged += (s, e) => setLower((double)lowerNumeric.Value);
            table.Controls.Add(lowerNumeric, 1, 1);
            table.Controls.Add(new Label { Text = "Верхняя граница:", Font = this.Font }, 0, 2);
            var upperNumeric = new NumericUpDown { DecimalPlaces = 2, Increment = 1, Minimum = 0, Maximum = 1000, Value = (decimal)initialUpper };
            upperNumeric.ValueChanged += (s, e) => setUpper((double)upperNumeric.Value);
            table.Controls.Add(upperNumeric, 1, 2);
            group.Controls.Add(table);
            return group;
        }
        private GroupBox CreateProbabilityGroup(string title, double initialProb, Action<double> setProb)
        {
            var group = new GroupBox { Text = title, BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold);
            var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, AutoSize = true };
            table.Controls.Add(new Label { Text = "Вероятность (p):", Font = this.Font }, 0, 0);
            var probNumeric = new NumericUpDown { DecimalPlaces = 2, Increment = 0.01M, Minimum = 0M, Maximum = 1, Value = (decimal)initialProb };
            probNumeric.ValueChanged += (s, e) => setProb((double)probNumeric.Value);
            table.Controls.Add(probNumeric, 1, 0);
            group.Controls.Add(table);
            return group;
        }
        private GroupBox CreateQueueGroup(string title, int initialSize, Action<int> setSize)
        {
            var group = new GroupBox { Text = title, BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold);
            var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, AutoSize = true };
            table.Controls.Add(new Label { Text = "Макс. размер:", Font = this.Font }, 0, 0);
            var sizeNumeric = new NumericUpDown { Minimum = 0, Maximum = 100, Value = initialSize };
            sizeNumeric.ValueChanged += (s, e) => setSize((int)sizeNumeric.Value);
            table.Controls.Add(sizeNumeric, 1, 0);
            group.Controls.Add(table);
            return group;
        }
        private void Simulate_Click(object sender, EventArgs e)
        {
            try
            {
                var system = new LabSubmissionSystem(studentAmount, maxQueueSize);
                var generatorDist = new ExponentialDistribution(generatorLambda);
                var validation = generatorDist.Validate();
                if (!string.IsNullOrEmpty(validation)) throw new ArgumentException(validation);
                var teachersDist = new List<IDistribution>
                {
                    new UniformDistribution(teacher1LowerBound, teacher1UpperBound),
                    new UniformDistribution(teacher2LowerBound, teacher2UpperBound)
                };
                foreach (var dist in teachersDist)
                {
                    validation = dist.Validate();
                    if (!string.IsNullOrEmpty(validation)) throw new ArgumentException(validation);
                }
                var reworkDist = new ExponentialDistribution(reworkLambda);
                validation = reworkDist.Validate();
                if (!string.IsNullOrEmpty(validation)) throw new ArgumentException(validation);
                var (rejectionProb, avgReworks) = system.SimulateEventBased(generatorDist, teachersDist, approveProbability, reworkDist);
                var rejectionTmp = $"{rejectionProb * 100:0.##}".TrimEnd('.');
                var reworksTmp = double.IsNaN(avgReworks) ? "0" : $"{avgReworks:0.##}".TrimEnd('.');
                resultLabel.Text = $"Вероятность отказа: {rejectionTmp}%. Среднее доработок на утвержденного: {reworksTmp}.";
                resultLabel.ForeColor = System.Drawing.Color.Black;
            }
            catch (ArgumentException ex)
            {
                resultLabel.Text = ex.Message;
                resultLabel.ForeColor = System.Drawing.Color.Red;
            }
            catch (Exception)
            {
                resultLabel.Text = "Недопускается наличие пустых полей!";
                resultLabel.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}