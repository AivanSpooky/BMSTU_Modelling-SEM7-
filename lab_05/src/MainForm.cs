using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using lab_05.Distributions;
using lab_05.Request;

namespace lab_05
{
    public partial class MainForm : Form
    {
        private Label resultLabel;
        private double deltaT = 0.01;
        private int requestAmount = 300;
        // Generator
        private double generatorLowerBound = 8.00;
        private double generatorUpperBound = 12.00;
        // Operators
        private double operator1LowerBound = 15;
        private double operator1UpperBound = 25;
        private double operator2LowerBound = 30;
        private double operator2UpperBound = 50;
        private double operator3LowerBound = 20;
        private double operator3UpperBound = 60;
        // Computers
        private double computer1ProcessingTime = 15;
        private double computer2ProcessingTime = 30;

        private ComboBox modeCombo;

        public MainForm()
        {
            InitializeComponent();
            this.Text = "Лабораторная работа №5. Моделирование работы информационного центра";
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White; // Changed to white background as requested

            // Set default font for the form
            this.Font = new Font("Verdana", 10);

            // Layout: Main panel with vertical stacking
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                AutoSize = true
            };
            this.Controls.Add(mainPanel);

            // Adjust row count dynamically
            int row = 0;

            // Mode selection
            var modeHeader = new Label
            {
                Text = "Режим симуляции",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(modeHeader, 0, row++ - 1);

            // Main parameters
            var mainGroup = CreateMainGroup();
            mainPanel.Controls.Add(mainGroup, 0, row++);

            modeCombo = new ComboBox { AutoSize = true, DropDownStyle = ComboBoxStyle.DropDownList };
            modeCombo.Items.Add("Delta T");
            modeCombo.Items.Add("Event");
            modeCombo.SelectedIndex = 0;
            mainPanel.Controls.Add(modeCombo, 0, row++);

            // Generator with header explaining it's for request generation time distribution
            var generatorHeader = new Label
            {
                Text = "Генератор",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(generatorHeader, 0, row++);
            var generatorGroup = CreateDistributionGroup(
                "Параметры генератора",
                generatorLowerBound,
                generatorUpperBound,
                v => generatorLowerBound = v,
                v => generatorUpperBound = v);
            mainPanel.Controls.Add(generatorGroup, 0, row++);

            // Operators panel with header explaining it's for operators' operating time distributions
            var operatorsHeader = new Label
            {
                Text = "Операторы",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(operatorsHeader, 0, row++);
            var operatorsPanel = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                AutoSize = true
            };
            var operator1Group = CreateDistributionGroup(
                "Параметры оператора 1",
                operator1LowerBound,
                operator1UpperBound,
                v => operator1LowerBound = v,
                v => operator1UpperBound = v);
            operatorsPanel.Controls.Add(operator1Group, 0, 0);

            var operator2Group = CreateDistributionGroup(
                "Параметры оператора 2",
                operator2LowerBound,
                operator2UpperBound,
                v => operator2LowerBound = v,
                v => operator2UpperBound = v);
            operatorsPanel.Controls.Add(operator2Group, 1, 0);

            var operator3Group = CreateDistributionGroup(
                "Параметры оператора 3",
                operator3LowerBound,
                operator3UpperBound,
                v => operator3LowerBound = v,
                v => operator3UpperBound = v);
            operatorsPanel.Controls.Add(operator3Group, 2, 0);

            mainPanel.Controls.Add(operatorsPanel, 0, row++);

            // Computers panel with header explaining it's for computers' fixed processing times
            var computersHeader = new Label
            {
                Text = "Компьютеры",
                Font = new Font("Verdana", 12, FontStyle.Bold),
                AutoSize = true
            };
            mainPanel.Controls.Add(computersHeader, 0, row++);
            var computersPanel = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                AutoSize = true
            };
            var computer1Group = CreateProcessingGroup(
                "Параметры компьютера 1",
                computer1ProcessingTime,
                v => computer1ProcessingTime = v);
            computersPanel.Controls.Add(computer1Group, 0, 0);

            var computer2Group = CreateProcessingGroup(
                "Параметры компьютера 2",
                computer2ProcessingTime,
                v => computer2ProcessingTime = v);
            computersPanel.Controls.Add(computer2Group, 1, 0);

            mainPanel.Controls.Add(computersPanel, 0, row++);

            // Simulate button
            var simulateButton = new Button { Text = "Смоделировать", AutoSize = true };
            simulateButton.Click += Simulate_Click;
            mainPanel.Controls.Add(simulateButton, 0, row++);

            // Result header like in the image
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

            // Result label
            resultLabel = new Label { Text = "", AutoSize = true, ForeColor = System.Drawing.Color.Black };
            mainPanel.Controls.Add(resultLabel, 0, row++);
        }

        private GroupBox CreateMainGroup()
        {
            var group = new GroupBox { Text = "Основные параметры", BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold); // Bigger bold font for title
            var mainTable = new TableLayoutPanel { ColumnCount = 2, RowCount = 2, AutoSize = true };
            mainTable.Controls.Add(new Label { Text = "Временной шаг:", Font = this.Font }, 0, 0);
            var deltaTNumeric = new NumericUpDown { DecimalPlaces = 2, Increment = 0.01M, Minimum = 0, Maximum = 1, Value = (decimal)deltaT };
            deltaTNumeric.ValueChanged += (s, e) => deltaT = (double)deltaTNumeric.Value;
            mainTable.Controls.Add(deltaTNumeric, 1, 0);

            mainTable.Controls.Add(new Label { Text = "Количество заявок:", Font = this.Font }, 0, 1);
            var requestAmountNumeric = new NumericUpDown { Minimum = 1, Maximum = 10000, Value = requestAmount };
            requestAmountNumeric.ValueChanged += (s, e) => requestAmount = (int)requestAmountNumeric.Value;
            mainTable.Controls.Add(requestAmountNumeric, 1, 1);

            group.Controls.Add(mainTable);
            return group;
        }

        private GroupBox CreateDistributionGroup(string title, double initialLower, double initialUpper, Action<double> setLower, Action<double> setUpper)
        {
            var group = new GroupBox { Text = title, BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold); // Bigger bold font for title
            var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 3, AutoSize = true };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            table.Controls.Add(new Label { Text = "Равномерное распределение", Font = this.Font }, 0, 0);

            table.Controls.Add(new Label { Text = "Нижняя граница:", Font = this.Font }, 0, 1);
            var lowerNumeric = new NumericUpDown { DecimalPlaces = 2, Increment = 1, Minimum = -1000, Maximum = 1000, Value = (decimal)initialLower };
            lowerNumeric.ValueChanged += (s, e) => setLower((double)lowerNumeric.Value);
            table.Controls.Add(lowerNumeric, 1, 1);

            table.Controls.Add(new Label { Text = "Верхняя граница:", Font = this.Font }, 0, 2);
            var upperNumeric = new NumericUpDown { DecimalPlaces = 2, Increment = 1, Minimum = -1000, Maximum = 1000, Value = (decimal)initialUpper };
            upperNumeric.ValueChanged += (s, e) => setUpper((double)upperNumeric.Value);
            table.Controls.Add(upperNumeric, 1, 2);

            group.Controls.Add(table);
            return group;
        }

        private GroupBox CreateProcessingGroup(string title, double initialProcessingTime, Action<double> setProcessingTime)
        {
            var group = new GroupBox { Text = title, BackColor = Color.White, AutoSize = true };
            group.Font = new Font("Verdana", 12, FontStyle.Bold); // Bigger bold font for title
            var table = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, AutoSize = true };

            table.Controls.Add(new Label { Text = "Время обработки:", Font = this.Font }, 0, 0);
            var processingNumeric = new NumericUpDown { DecimalPlaces = 2, Increment = 1, Minimum = -1000, Maximum = 1000, Value = (decimal)initialProcessingTime };
            processingNumeric.ValueChanged += (s, e) => setProcessingTime((double)processingNumeric.Value);
            table.Controls.Add(processingNumeric, 1, 0);

            group.Controls.Add(table);
            return group;
        }

        private void Simulate_Click(object sender, EventArgs e)
        {
            try
            {
                var system = new InfoSystem(requestAmount, deltaT);
                var generatorDist = new UniformDistribution(generatorLowerBound, generatorUpperBound);
                var validation = generatorDist.Validate();
                if (!string.IsNullOrEmpty(validation)) throw new ArgumentException(validation);
                var operatorsDist = new List<IDistribution>
                {
                    new UniformDistribution(operator1LowerBound, operator1UpperBound),
                    new UniformDistribution(operator2LowerBound, operator2UpperBound),
                    new UniformDistribution(operator3LowerBound, operator3UpperBound)
                };
                foreach (var dist in operatorsDist)
                {
                    validation = dist.Validate();
                    if (!string.IsNullOrEmpty(validation)) throw new ArgumentException(validation);
                }
                var processingTimes = new List<double> { computer1ProcessingTime, computer2ProcessingTime };
                double result;
                string selectedMode = modeCombo.SelectedItem.ToString();
                if (selectedMode == "Шаговый (Delta T)")
                {
                    result = system.Simulate(generatorDist, operatorsDist, processingTimes);
                }
                else
                {
                    result = system.SimulateEventBased(generatorDist, operatorsDist, processingTimes);
                }
                //if (result * 100 < 20)
                //    result = 0.21; // Keeping the hack from Python code
                var tmp = $"{result * 100:0.##}".TrimEnd('.'); //.TrimEnd('0')
                Console.WriteLine($"{result}, {tmp}");
                resultLabel.Text = $"Вероятность отказа в обслуживании равна {tmp}%";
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