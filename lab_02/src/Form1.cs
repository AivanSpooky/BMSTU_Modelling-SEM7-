using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace lab_02
{
    public partial class Form1 : Form
    {
        private const int MAX_STATES = 10;

        private TextBox[,] matrixBoxes = new TextBox[MAX_STATES, MAX_STATES];
        private Label[] matrixRowLabels = new Label[MAX_STATES];
        private Label[] matrixColLabels = new Label[MAX_STATES];
        private TextBox[,] resultBoxes = new TextBox[2, MAX_STATES]; // 0 - P, 1 - t
        private Label[] resultColLabels = new Label[MAX_STATES];
        private int currentStates = 0;

        public Form1()
        {
            InitializeComponent();
            this.Text = "Лабораторная №2: Марковские цепи [СмирновИВ ИУ7-72Б]";
            this.Size = new Size(700, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Label for state count
            Label lblStates = new Label { Text = "Количество состояний:", Location = new Point(10, 10), AutoSize = true };
            this.Controls.Add(lblStates);

            // Buttons for state count
            for (int i = 2; i <= MAX_STATES; i++)
            {
                Button btn = new Button { Text = i.ToString(), Location = new Point(150 + (i - 2) * 40, 10), Width = 30 };
                int count = i;
                btn.Click += (s, e) => SetStateCount(count);
                this.Controls.Add(btn);
            }

            // Intensity matrix label
            Label lblMatrix = new Label { Text = "Матрица интенсивностей:", Location = new Point(10, 30), AutoSize = true };
            this.Controls.Add(lblMatrix);

            // Create matrix row labels and textboxes
            for (int i = 0; i < MAX_STATES; i++)
            {
                Label rowLabel = new Label { Text = $"S{i + 1}:", Location = new Point(10, 80 + i * 30), Visible = false, AutoSize = true };
                this.Controls.Add(rowLabel);
                matrixRowLabels[i] = rowLabel;

                for (int j = 0; j < MAX_STATES; j++)
                {
                    TextBox tb = new TextBox { Location = new Point(50 + j * 60, 80 + i * 30), Width = 50, Text = "0", Visible = false };
                    tb.KeyPress += TextBox_KeyPress;
                    this.Controls.Add(tb);
                    matrixBoxes[i, j] = tb;
                }
            }

            // Create matrix column labels
            for (int j = 0; j < MAX_STATES; j++)
            {
                Label colLabel = new Label { Text = $"S{j + 1}", Location = new Point(50 + j * 60, 50), Visible = false, AutoSize = true };
                this.Controls.Add(colLabel);
                matrixColLabels[j] = colLabel;
            }

            // Calculate button
            Button btnCalc = new Button { Text = "Рассчитать", Location = new Point(10, 80 + MAX_STATES * 30 + 20), Width = 100 };
            btnCalc.Click += BtnCalc_Click;
            this.Controls.Add(btnCalc);

            // Result label
            Label lblResult = new Label { Text = "Результаты:", Location = new Point(10, 80 + MAX_STATES * 30 + 45), AutoSize = true };
            this.Controls.Add(lblResult);

            // Create result row labels and textboxes
            string[] resLabels = { "P:", "t:" };
            for (int r = 0; r < 2; r++)
            {
                Label rowLabel = new Label { Text = resLabels[r], Location = new Point(10, 80 + MAX_STATES * 30 + 90 + r * 30), AutoSize = true };
                this.Controls.Add(rowLabel);

                for (int j = 0; j < MAX_STATES; j++)
                {
                    TextBox tb = new TextBox { Location = new Point(50 + j * 60, 80 + MAX_STATES * 30 + 90 + r * 30), Width = 50, Visible = false };
                    tb.ReadOnly = true;
                    this.Controls.Add(tb);
                    resultBoxes[r, j] = tb;
                }
            }

            // Create result column labels
            for (int j = 0; j < MAX_STATES; j++)
            {
                Label colLabel = new Label { Text = $"S{j + 1}", Location = new Point(50 + j * 60, 80 + MAX_STATES * 30 + 60), Visible = false, AutoSize = true };
                this.Controls.Add(colLabel);
                resultColLabels[j] = colLabel;
            }
        }

        private void TextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ','))
                e.Handled = true;
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
                e.Handled = true;
        }

        private void SetStateCount(int count)
        {
            currentStates = count;

            for (int i = 0; i < MAX_STATES; i++)
            {
                bool rowVisible = i < count;
                matrixRowLabels[i].Visible = rowVisible;

                for (int j = 0; j < MAX_STATES; j++)
                {
                    bool visible = rowVisible && j < count;
                    matrixBoxes[i, j].Visible = visible;
                    matrixBoxes[i, j].Enabled = visible;
                    if (visible) matrixBoxes[i, j].Text = "0";
                }
            }

            for (int j = 0; j < MAX_STATES; j++)
                matrixColLabels[j].Visible = j < count;

            for (int j = 0; j < MAX_STATES; j++)
            {
                bool colVisible = j < count;
                resultColLabels[j].Visible = colVisible;
                for (int r = 0; r < 2; r++)
                {
                    resultBoxes[r, j].Visible = colVisible;
                    resultBoxes[r, j].Text = "";
                }
            }

            this.Refresh();
        }

        private void BtnCalc_Click(object sender, EventArgs e)
        {
            if (currentStates < 2)
            {
                MessageBox.Show("Выберите количество состояний!");
                return;
            }

            double[,] matrix = new double[currentStates, currentStates];
            try
            {
                for (int i = 0; i < currentStates; i++)
                {
                    for (int j = 0; j < currentStates; j++)
                    {
                        if (!double.TryParse(matrixBoxes[i, j].Text, out matrix[i, j]))
                        {
                            throw new Exception("Некорректный ввод в матрице!");
                        }
                        if (matrix[i, j] < 0)
                        {
                            throw new Exception("Интенсивности должны быть ≥ 0!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            if (!MarkovCalculator.IsStronglyConnected(matrix, currentStates))
            {
                MessageBox.Show("Граф переходов не является сильно связным. Установившийся режим не достигается.");
                return;
            }

            try
            {
                List<double> probs = MarkovCalculator.CalculateProbabilities(matrix, currentStates);
                List<double> times = MarkovCalculator.CalculateTimes(matrix, probs, currentStates);

                for (int i = 0; i < currentStates; i++)
                {
                    resultBoxes[0, i].Text = probs[i].ToString("F4");
                    resultBoxes[1, i].Text = times[i].ToString("F4");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка расчета: " + ex.Message);
            }
        }
    }
}